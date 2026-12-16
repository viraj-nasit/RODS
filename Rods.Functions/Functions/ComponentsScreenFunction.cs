using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;
using OccurrenceRepository = TSB.RODS.Data.Repositories.OccurrenceRepository;

namespace RODS.Functions.Functions;

public class ComponentsScreenFunction(ILogger<ComponentsScreenFunction> logger, ComponentsRepository components,
    SecurityRepository security, OccurrenceRepository occurrences, CassRepository cass)
{
    [Function(nameof(GetComponentsScreen))]
    public Task<HttpResponseData> GetComponentsScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "componentsScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, false, ct);

    [Function(nameof(SaveComponentsScreen))]
    public Task<HttpResponseData> SaveComponentsScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "componentsScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, true, ct);

    [Function(nameof(DeleteOccurrenceComponent))]
    public Task<HttpResponseData> DeleteOccurrenceComponent(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "componentsScreen/{userId}/{occNo}/{componentSeq:int}")] HttpRequestData req,
        string userId, string occNo, int componentSeq, CancellationToken ct) => Handle(req, userId, occNo, false, ct, componentSeq);

    private async Task<HttpResponseData> Handle(HttpRequestData req, string userId, string occNo, bool save, CancellationToken ct, int? componentSeq = null)
    {
        try
        {
            var (occurrence, canWrite, auditUser) = await OccurrenceScreenAccess.ResolveAsync(req, userId, occNo, security, occurrences, cass, ct);
            if (componentSeq.HasValue)
            {
                if (!canWrite) throw new UnauthorizedAccessException();
                if (componentSeq.Value <= 0 || await components.GetComponent(occurrence.OccId, componentSeq.Value) is null)
                    throw new KeyNotFoundException();
                if (!await components.DeleteCOMPONENT(occurrence.OccId, componentSeq.Value)) throw new KeyNotFoundException();
                return await Json(req, HttpStatusCode.OK, new { saved = true }, ct);
            }
            if (save)
            {
                if (!canWrite) throw new UnauthorizedAccessException();
                var input = await req.ReadFromJsonAsync<ComponentVm>(ct) ?? throw new ArgumentException("components_invalid_value");
                if (input.OccId != occurrence.OccId || !string.Equals(input.OccNo, occurrence.OccNo, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("components_invalid_value");
                input.OccNo = occurrence.OccNo;
                await components.SaveScreenAsync(input, auditUser, ct);
                return await Json(req, HttpStatusCode.OK, new { saved = true }, ct);
            }
            return await Json(req, HttpStatusCode.OK, new { canWrite, data = await components.GetScreenAsync(occurrence.OccId, ct) }, ct);
        }
        catch (UnauthorizedAccessException) { return await Json(req, HttpStatusCode.Forbidden, new { error = "track_no_access" }, ct); }
        catch (KeyNotFoundException) { return await Json(req, HttpStatusCode.NotFound, new { error = "track_not_found" }, ct); }
        catch (Exception ex) when (ex is ArgumentException or JsonException)
        { return await Json(req, HttpStatusCode.BadRequest, new { error = ex is JsonException ? "components_invalid_value" : ex.Message }, ct); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unable to process components for {OccurrenceNumber}.", occNo);
            return await Json(req, HttpStatusCode.InternalServerError, new { error = componentSeq.HasValue ? "components_delete_failed" : save ? "components_save_failed" : "components_load_failed" }, ct);
        }
    }

    private static async Task<HttpResponseData> Json(HttpRequestData req, HttpStatusCode status, object body, CancellationToken ct)
    {
        var response = req.CreateResponse(status);
        await response.WriteAsJsonAsync(body, ct); response.StatusCode = status; return response;
    }
}

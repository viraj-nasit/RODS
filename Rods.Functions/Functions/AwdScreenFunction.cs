using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;
using OccurrenceRepository = TSB.RODS.Data.Repositories.OccurrenceRepository;

namespace RODS.Functions.Functions;

public class AwdScreenFunction(ILogger<AwdScreenFunction> logger, CrossingsRepository crossings,
    SecurityRepository security, OccurrenceRepository occurrences, CassRepository cass, MissingMandatoryRepository mandatory)
{
    [Function(nameof(GetOccurrenceAwdScreen))]
    [OpenApiOperation(operationId: nameof(GetOccurrenceAwdScreen), tags: ["Crossing"])]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(AwdScreenVm))]
    public Task<HttpResponseData> GetOccurrenceAwdScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "awdScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, false, ct);

    [Function(nameof(SaveOccurrenceAwdScreen))]
    [OpenApiOperation(operationId: nameof(SaveOccurrenceAwdScreen), tags: ["Crossing"])]
    [OpenApiRequestBody("application/json", typeof(AwdVm))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(AwdScreenVm))]
    public Task<HttpResponseData> SaveOccurrenceAwdScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "awdScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, true, ct);

    private async Task<HttpResponseData> Handle(HttpRequestData req, string userId, string occNo, bool save, CancellationToken ct)
    {
        try
        {
            var (occurrence, canWrite, auditUser) = await OccurrenceScreenAccess.ResolveAsync(req, userId, occNo, security, occurrences, cass, ct);
            if (save)
            {
                if (!canWrite) throw new UnauthorizedAccessException();
                var input = await req.ReadFromJsonAsync<AwdVm>(ct) ?? throw new ArgumentException("awd_invalid_value");
                if (input.OccId != occurrence.OccId || !string.Equals(input.OccNo, occurrence.OccNo, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("awd_invalid_value");
                await crossings.SaveAwdScreenAsync(input, auditUser, ct);
            }
            var screen = await crossings.GetAwdScreenAsync(occurrence.OccId, ct);
            screen.CanWrite = canWrite;
            screen.AwdTypeRequired = await mandatory.IsAwdTypeRequiredAsync(occurrence.OccId, ct);
            return await Json(req, HttpStatusCode.OK, screen, ct);
        }
        catch (UnauthorizedAccessException) { return await Json(req, HttpStatusCode.Forbidden, new { error = "track_no_access" }, ct); }
        catch (KeyNotFoundException) { return await Json(req, HttpStatusCode.NotFound, new { error = "track_not_found" }, ct); }
        catch (Exception ex) when (ex is ArgumentException or JsonException)
        { return await Json(req, HttpStatusCode.BadRequest, new { error = ex is JsonException ? "awd_invalid_value" : ex.Message }, ct); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unable to process AWD for {OccurrenceNumber}.", occNo);
            return await Json(req, HttpStatusCode.InternalServerError, new { error = save ? "awd_save_failed" : "awd_load_failed" }, ct);
        }
    }

    private static async Task<HttpResponseData> Json(HttpRequestData req, HttpStatusCode status, object body, CancellationToken ct)
    {
        var response = req.CreateResponse(status);
        await response.WriteAsJsonAsync(body, ct); response.StatusCode = status; return response;
    }
}

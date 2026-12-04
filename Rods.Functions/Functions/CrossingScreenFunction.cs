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

public class CrossingScreenFunction(ILogger<CrossingScreenFunction> logger, CrossingsRepository crossings,
    SecurityRepository security, OccurrenceRepository occurrences, CassRepository cass, MissingMandatoryRepository mandatory)
{
    [Function(nameof(GetOccurrenceCrossingScreen))]
    [OpenApiOperation(operationId: nameof(GetOccurrenceCrossingScreen), tags: ["Crossing"])]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(CrossingScreenVm))]
    public Task<HttpResponseData> GetOccurrenceCrossingScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "crossingScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, false, false, ct);

    [Function(nameof(SaveOccurrenceCrossingScreen))]
    [OpenApiOperation(operationId: nameof(SaveOccurrenceCrossingScreen), tags: ["Crossing"])]
    [OpenApiRequestBody("application/json", typeof(CrossingVm))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(CrossingScreenVm))]
    public Task<HttpResponseData> SaveOccurrenceCrossingScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "crossingScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, true, false, ct);

    [Function(nameof(SearchOccurrenceCrossings))]
    [OpenApiOperation(operationId: nameof(SearchOccurrenceCrossings), tags: ["Crossing"])]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(CrossingLookupPageVm))]
    public Task<HttpResponseData> SearchOccurrenceCrossings(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "crossingScreen/{userId}/{occNo}/locations")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, false, true, ct);

    private async Task<HttpResponseData> Handle(HttpRequestData req, string userId, string occNo, bool save, bool search, CancellationToken ct)
    {
        try
        {
            var (occurrence, canWrite, auditUser) = await OccurrenceScreenAccess.ResolveAsync(req, userId, occNo, security, occurrences, cass, ct);
            if (search)
            {
                var mode = req.Query["mode"] ?? "occurrence";
                var subdivision = Number(req.Query["subdivisionId"], null);
                var page = Number(req.Query["page"], 1)!.Value;
                var pageSize = Number(req.Query["pageSize"], 10)!.Value;
                var all = req.Query["allMileage"] ?? "false";
                if (all is not ("true" or "false")) throw new ArgumentException("crossing_invalid_search");
                return await Json(req, HttpStatusCode.OK,
                    await crossings.FindCrossingsAsync(occurrence.OccId, mode, subdivision, all == "true", page, pageSize, ct), ct);
            }
            if (save)
            {
                if (!canWrite) throw new UnauthorizedAccessException();
                var input = await req.ReadFromJsonAsync<CrossingVm>(ct) ?? throw new ArgumentException("crossing_invalid_number");
                if (input.OccId != occurrence.OccId || !string.Equals(input.OccNo, occurrence.OccNo, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("crossing_invalid_search");
                await crossings.SaveCrossingScreenAsync(input, auditUser, ct);
            }
            var screen = await crossings.GetCrossingScreenAsync(occurrence.OccId, ct);
            screen.CanWrite = canWrite;
            screen.RequiredFields = await mandatory.GetRequiredCrossingFieldsAsync(occurrence.OccId, ct);
            return await Json(req, HttpStatusCode.OK, screen, ct);
        }
        catch (UnauthorizedAccessException) { return await Json(req, HttpStatusCode.Forbidden, new { error = "track_no_access" }, ct); }
        catch (KeyNotFoundException) { return await Json(req, HttpStatusCode.NotFound, new { error = "track_not_found" }, ct); }
        catch (Exception ex) when (ex is ArgumentException or JsonException)
        { return await Json(req, HttpStatusCode.BadRequest, new { error = ex is JsonException ? "crossing_invalid_number" : ex.Message }, ct); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unable to process Crossing for {OccurrenceNumber}.", occNo);
            return await Json(req, HttpStatusCode.InternalServerError, new { error = save ? "crossing_save_failed" : "crossing_load_failed" }, ct);
        }
    }

    private static int? Number(string? text, int? fallback) => text is null ? fallback :
        int.TryParse(text, out var value) ? value : throw new ArgumentException("crossing_invalid_search");

    private static async Task<HttpResponseData> Json(HttpRequestData req, HttpStatusCode status, object body, CancellationToken ct)
    {
        var response = req.CreateResponse(status);
        await response.WriteAsJsonAsync(body, ct);
        response.StatusCode = status;
        return response;
    }
}

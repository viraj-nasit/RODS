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

public class TrainSignalsScreenFunction(ILogger<TrainSignalsScreenFunction> logger, TrainRepository trains,
    SecurityRepository security, OccurrenceRepository occurrences, CassRepository cass)
{
    [Function(nameof(GetOccurrenceTrainSignals))]
    [OpenApiOperation(operationId: nameof(GetOccurrenceTrainSignals), tags: ["Train"])]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(TrainSignalsScreenVm))]
    public Task<HttpResponseData> GetOccurrenceTrainSignals(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "trainSignalsScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, false, ct);

    [Function(nameof(SaveOccurrenceTrainSignals))]
    [OpenApiOperation(operationId: nameof(SaveOccurrenceTrainSignals), tags: ["Train"])]
    [OpenApiRequestBody("application/json", typeof(TrainSignalsSaveVm))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(TrainSignalsScreenVm))]
    public Task<HttpResponseData> SaveOccurrenceTrainSignals(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "trainSignalsScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, true, ct);

    private async Task<HttpResponseData> Handle(HttpRequestData req, string userId, string occNo, bool save, CancellationToken ct)
    {
        try
        {
            var (occurrence, canWrite, auditUser) = await OccurrenceScreenAccess.ResolveAsync(req, userId, occNo, security, occurrences, cass, ct);
            int? sequence = null;
            if (save)
            {
                if (!canWrite) throw new UnauthorizedAccessException();
                var input = await req.ReadFromJsonAsync<TrainSignalsSaveVm>(ct) ?? throw new ArgumentException("signals_invalid_value");
                if (input.Signal is null || input.Signal.OCC_ID != occurrence.OccId || input.Signal.TRAIN_SEQ <= 0 ||
                    !string.Equals(input.Signal.OCC_NO, occurrence.OccNo, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("signals_invalid_value");
                input.Signal.OCC_NO = occurrence.OccNo;
                sequence = await trains.SaveTrainSignalsScreenAsync(input, auditUser, ct);
            }
            var result = await trains.GetTrainSignalsScreenAsync(occurrence.OccId, occurrence.OccNo, ct);
            result.CanWrite = canWrite; result.SavedTrainSeq = sequence;
            return await Json(req, HttpStatusCode.OK, result, ct);
        }
        catch (UnauthorizedAccessException) { return await Json(req, HttpStatusCode.Forbidden, new { error = "train_no_access" }, ct); }
        catch (KeyNotFoundException) { return await Json(req, HttpStatusCode.NotFound, new { error = "train_not_found" }, ct); }
        catch (Exception ex) when (ex is ArgumentException or JsonException)
        { return await Json(req, HttpStatusCode.BadRequest, new { error = ex is JsonException ? "signals_invalid_value" : ex.Message }, ct); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unable to process Signals for {OccurrenceNumber}.", occNo);
            return await Json(req, HttpStatusCode.InternalServerError, new { error = save ? "signals_save_failed" : "signals_load_failed" }, ct);
        }
    }

    private static async Task<HttpResponseData> Json(HttpRequestData req, HttpStatusCode status, object body, CancellationToken ct)
    {
        var response = req.CreateResponse(status);
        await response.WriteAsJsonAsync(body, ct); response.StatusCode = status; return response;
    }
}

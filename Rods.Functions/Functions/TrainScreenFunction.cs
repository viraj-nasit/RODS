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

public class TrainScreenFunction(ILogger<TrainScreenFunction> logger, TrainRepository trains,
    SecurityRepository security, OccurrenceRepository occurrences, CassRepository cass, MissingMandatoryRepository mandatory)
{
    [Function(nameof(GetOccurrenceTrainScreen))]
    [OpenApiOperation(operationId: nameof(GetOccurrenceTrainScreen), tags: ["Train"])]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(TrainScreenVm))]
    public Task<HttpResponseData> GetOccurrenceTrainScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "trainScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, "read", 0, ct);

    [Function(nameof(SaveOccurrenceTrainScreen))]
    [OpenApiOperation(operationId: nameof(SaveOccurrenceTrainScreen), tags: ["Train"])]
    [OpenApiRequestBody("application/json", typeof(TrainScreenItemVm))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(TrainScreenVm))]
    public Task<HttpResponseData> SaveOccurrenceTrainScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "trainScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, "save", 0, ct);

    [Function(nameof(SaveOccurrenceTrainOperation))]
    [OpenApiOperation(operationId: nameof(SaveOccurrenceTrainOperation), tags: ["Train"])]
    [OpenApiRequestBody("application/json", typeof(TrainOperationVm))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(TrainScreenVm))]
    public Task<HttpResponseData> SaveOccurrenceTrainOperation(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "trainOperationScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, "operation", 0, ct);

    [Function(nameof(RemoveOccurrenceTrain))]
    [OpenApiOperation(operationId: nameof(RemoveOccurrenceTrain), tags: ["Train"])]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(TrainScreenVm))]
    public Task<HttpResponseData> RemoveOccurrenceTrain(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "trainScreen/{userId}/{occNo}/{sequence:int}")] HttpRequestData req,
        string userId, string occNo, int sequence, CancellationToken ct) => Handle(req, userId, occNo, "delete", sequence, ct);

    private async Task<HttpResponseData> Handle(HttpRequestData req, string userId, string occNo,
        string action, int sequence, CancellationToken ct)
    {
        try
        {
            var (occurrence, canWrite, auditUser) = await OccurrenceScreenAccess.ResolveAsync(req, userId, occNo, security, occurrences, cass, ct);
            int? savedSequence = null;
            if (action != "read")
            {
                if (!canWrite) throw new UnauthorizedAccessException();
                if (action == "save")
                {
                    var input = await req.ReadFromJsonAsync<TrainScreenItemVm>(ct)
                        ?? throw new ArgumentException("Train details are required.");
                    if (input.Train is null || input.Operation is null || input.Train.OCC_ID != occurrence.OccId ||
                        !string.Equals(input.Train.OCC_NO, occurrence.OccNo, StringComparison.OrdinalIgnoreCase) || input.Train.TRAIN_SEQ < 0 ||
                        input.Operation.OccId != occurrence.OccId || input.Operation.TrainSeq != input.Train.TRAIN_SEQ ||
                        !string.Equals(input.Operation.OccNo, occurrence.OccNo, StringComparison.OrdinalIgnoreCase))
                        throw new ArgumentException("Train identifiers do not match.");
                    input.Train.OCC_NO = occurrence.OccNo;
                    savedSequence = await trains.SaveTrainScreenAsync(input, auditUser, ct);
                }
                else if (action == "operation")
                {
                    var input = await req.ReadFromJsonAsync<TrainOperationVm>(ct) ?? throw new ArgumentException("train_invalid_operation");
                    if (input.OccId != occurrence.OccId || input.TrainSeq <= 0 ||
                        !string.Equals(input.OccNo, occurrence.OccNo, StringComparison.OrdinalIgnoreCase))
                        throw new ArgumentException("train_invalid_operation");
                    savedSequence = await trains.SaveTrainOperationScreenAsync(input, auditUser, ct);
                }
                else
                {
                    if (sequence <= 0) throw new ArgumentException("Invalid train sequence.");
                    await trains.DeleteTrainScreenAsync(occurrence.OccId, sequence, ct);
                }
            }
            var result = await trains.GetTrainScreenAsync(occurrence.OccId, occurrence.OccNo, ct);
            result.CanWrite = canWrite;
            var mandatoryRules = await mandatory.GetApplicableTrainMandatoryRulesAsync(occurrence.OccId, ct);
            foreach (var train in result.Trains)
                train.MandatoryRules = mandatoryRules.GetValueOrDefault(train.Train.TRAIN_SEQ) ?? [];
            result.CrewMandatoryRules = await mandatory.GetApplicableCrewMandatoryRulesAsync(occurrence.OccId, ct);
            result.SavedTrainSeq = savedSequence;
            return await Json(req, HttpStatusCode.OK, result, ct);
        }
        catch (UnauthorizedAccessException) { return await Json(req, HttpStatusCode.Forbidden, new { error = "train_no_access" }, ct); }
        catch (KeyNotFoundException) { return await Json(req, HttpStatusCode.NotFound, new { error = "train_not_found" }, ct); }
        catch (Exception ex) when (ex is ArgumentException or JsonException)
        { return await Json(req, HttpStatusCode.BadRequest, new { error = ex.Message }, ct); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unable to process train details for {OccurrenceNumber}.", occNo);
            return await Json(req, HttpStatusCode.InternalServerError, new { error = "train_save_failed" }, ct);
        }
    }

    private static async Task<HttpResponseData> Json(HttpRequestData req, HttpStatusCode status, object body, CancellationToken ct)
    {
        var response = req.CreateResponse(status);
        await response.WriteAsJsonAsync(body, ct);
        response.StatusCode = status;
        return response;
    }
}

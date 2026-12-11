using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data;
using Microsoft.OpenApi.Models;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;
using OccurrenceRepository = TSB.RODS.Data.Repositories.OccurrenceRepository;

namespace RODS.Functions.Functions;

public class EquipmentScreenFunction(
    ILogger<EquipmentScreenFunction> logger,
    RollingStockRepository rollingStock,
    SecurityRepository security,
    OccurrenceRepository occurrences,
    CassRepository cass)
{
    [Function(nameof(GetOccurrenceEquipmentScreen))]
    [OpenApiOperation(operationId: nameof(GetOccurrenceEquipmentScreen), tags: ["Rolling Stock"])]
    [OpenApiParameter(name: "trainSeq", In = ParameterLocation.Query, Required = false, Type = typeof(int))]
    [OpenApiParameter(name: "rsInitialSeq", In = ParameterLocation.Query, Required = false, Type = typeof(int))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(EquipmentScreenVm))]
    [OpenApiResponseWithBody(HttpStatusCode.BadRequest, "application/json", typeof(EquipmentScreenErrorVm))]
    [OpenApiResponseWithBody(HttpStatusCode.Forbidden, "application/json", typeof(EquipmentScreenErrorVm))]
    [OpenApiResponseWithBody(HttpStatusCode.NotFound, "application/json", typeof(EquipmentScreenErrorVm))]
    [OpenApiResponseWithBody(HttpStatusCode.InternalServerError, "application/json", typeof(EquipmentScreenErrorVm))]
    [OpenApiResponseWithBody(HttpStatusCode.GatewayTimeout, "application/json", typeof(EquipmentScreenErrorVm))]
    [OpenApiResponseWithoutBody(HttpStatusCode.ServiceUnavailable)]
    public Task<HttpResponseData> GetOccurrenceEquipmentScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "equipmentScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, false, ct);

    [Function(nameof(SaveOccurrenceEquipmentScreen))]
    [OpenApiOperation(operationId: nameof(SaveOccurrenceEquipmentScreen), tags: ["Rolling Stock"])]
    [OpenApiRequestBody("application/json", typeof(EquipmentVm))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(EquipmentScreenVm))]
    [OpenApiResponseWithBody(HttpStatusCode.BadRequest, "application/json", typeof(EquipmentScreenErrorVm))]
    [OpenApiResponseWithBody(HttpStatusCode.Forbidden, "application/json", typeof(EquipmentScreenErrorVm))]
    [OpenApiResponseWithBody(HttpStatusCode.NotFound, "application/json", typeof(EquipmentScreenErrorVm))]
    [OpenApiResponseWithBody(HttpStatusCode.InternalServerError, "application/json", typeof(EquipmentScreenErrorVm))]
    [OpenApiResponseWithBody(HttpStatusCode.GatewayTimeout, "application/json", typeof(EquipmentScreenErrorVm))]
    [OpenApiResponseWithoutBody(HttpStatusCode.ServiceUnavailable)]
    public Task<HttpResponseData> SaveOccurrenceEquipmentScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "equipmentScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, true, ct);

    private async Task<HttpResponseData> Handle(
        HttpRequestData req,
        string userId,
        string occNo,
        bool save,
        CancellationToken ct)
    {
        try
        {
            var (occurrence, canWrite, auditUser) = await OccurrenceScreenAccess.ResolveAsync(
                req, userId, occNo, security, occurrences, cass, ct);

            int? trainSeq = ReadSequence(req, "trainSeq");
            int? rsInitialSeq = ReadSequence(req, "rsInitialSeq");
            if (save)
            {
                if (!canWrite) throw new UnauthorizedAccessException();
                var input = await req.ReadFromJsonAsync<EquipmentVm>(ct)
                    ?? throw new ArgumentException("equipment_invalid_value");
                await rollingStock.SaveEquipmentScreenAsync(
                    occurrence.OccId, occurrence.OccNo, occurrence.OccDt, input, auditUser, ct);
                trainSeq = input.TRAIN_SEQ;
                rsInitialSeq = input.RS_INITIAL_SEQ;
            }

            var screen = await rollingStock.GetEquipmentScreenAsync(
                occurrence.OccId, occurrence.OccNo, occurrence.OccDt, trainSeq, rsInitialSeq, ct);
            screen.CanWrite = canWrite;
            return await Json(req, HttpStatusCode.OK, screen, ct);
        }
        catch (UnauthorizedAccessException)
        {
            return await Json(req, HttpStatusCode.Forbidden, new { error = "equipment_no_access" }, ct);
        }
        catch (KeyNotFoundException)
        {
            return await Json(req, HttpStatusCode.NotFound, new { error = "equipment_not_found" }, ct);
        }
        catch (Exception ex) when (ex is ArgumentException or JsonException)
        {
            var error = ex is JsonException ? "equipment_invalid_value" : ex.Message;
            return await Json(req, HttpStatusCode.BadRequest, new { error }, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            logger.LogInformation("Equipment request for {OccurrenceNumber} was canceled.", occNo);
            return req.CreateResponse(HttpStatusCode.ServiceUnavailable);
        }
        catch (OperationCanceledException ex)
        {
            logger.LogError(ex, "Equipment request timed out for {OccurrenceNumber}.", occNo);
            return await Json(req, HttpStatusCode.GatewayTimeout,
                new { error = save ? "equipment_save_failed" : "equipment_load_failed" }, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unable to process Equipment for {OccurrenceNumber}.", occNo);
            return await Json(req, HttpStatusCode.InternalServerError,
                new { error = save ? "equipment_save_failed" : "equipment_load_failed" }, ct);
        }
    }

    private static int? ReadSequence(HttpRequestData req, string key)
    {
        var value = req.Query[key];
        if (string.IsNullOrEmpty(value)) return null;
        if (!int.TryParse(value, out var sequence) || sequence < 0)
            throw new ArgumentException("equipment_invalid_selection");
        return sequence;
    }

    private static async Task<HttpResponseData> Json(
        HttpRequestData req, HttpStatusCode status, object body, CancellationToken ct)
    {
        var response = req.CreateResponse(status);
        await response.WriteAsJsonAsync(body, ct);
        response.StatusCode = status;
        return response;
    }
}

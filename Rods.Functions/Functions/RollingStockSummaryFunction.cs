using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;
using OccurrenceRepository = TSB.RODS.Data.Repositories.OccurrenceRepository;

namespace RODS.Functions.Functions;

public class RollingStockSummaryFunction(ILogger<RollingStockSummaryFunction> logger,
    RollingStockRepository rollingStock, SecurityRepository security, OccurrenceRepository occurrences, CassRepository cass)
{
    [Function(nameof(GetOccurrenceRollingStockSummary))]
    [OpenApiOperation(operationId: nameof(GetOccurrenceRollingStockSummary), tags: ["Rolling Stock"])]
    [OpenApiParameter(name: "trainSeq", In = ParameterLocation.Query, Required = false, Type = typeof(int))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(RollingStockSummaryVm))]
    public async Task<HttpResponseData> GetOccurrenceRollingStockSummary(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "rollingStockSummary/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct)
    {
        try
        {
            var (occurrence, _, _) = await OccurrenceScreenAccess.ResolveAsync(req, userId, occNo, security, occurrences, cass, ct);
            var value = req.Query["trainSeq"];
            int? sequence = null;
            if (!string.IsNullOrEmpty(value))
            {
                if (!int.TryParse(value, out var parsed) || parsed < 0) throw new ArgumentException("train_invalid_value");
                sequence = parsed;
            }
            var screen = await rollingStock.GetSummaryAsync(occurrence.OccId, occurrence.OccNo, sequence, ct);
            return await Json(req, HttpStatusCode.OK, screen, ct);
        }
        catch (UnauthorizedAccessException) { return await Json(req, HttpStatusCode.Forbidden, new { error = "train_no_access" }, ct); }
        catch (KeyNotFoundException) { return await Json(req, HttpStatusCode.NotFound, new { error = "train_not_found" }, ct); }
        catch (ArgumentException ex) { return await Json(req, HttpStatusCode.BadRequest, new { error = ex.Message }, ct); }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { return req.CreateResponse(HttpStatusCode.ServiceUnavailable); }
        catch (OperationCanceledException ex)
        {
            logger.LogError(ex, "Rolling Stock Summary timed out for {OccurrenceNumber}.", occNo);
            return await Json(req, HttpStatusCode.GatewayTimeout, new { error = "rs_summary_load_failed" }, ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unable to load Rolling Stock Summary for {OccurrenceNumber}.", occNo);
            return await Json(req, HttpStatusCode.InternalServerError, new { error = "rs_summary_load_failed" }, ct);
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

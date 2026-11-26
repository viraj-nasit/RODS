using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data.Models;

namespace RODS.Functions.Functions;

public partial class TrackScreenFunction
{
    [Function(nameof(GetOccurrenceGeometryScreen))]
    [OpenApiOperation(operationId: nameof(GetOccurrenceGeometryScreen), tags: ["Tracks"])]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(GeometryScreenVm))]
    public Task<HttpResponseData> GetOccurrenceGeometryScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "geometryScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => HandleGeometry(req, userId, occNo, false, ct);

    [Function(nameof(SaveOccurrenceGeometryScreen))]
    [OpenApiOperation(operationId: nameof(SaveOccurrenceGeometryScreen), tags: ["Tracks"])]
    [OpenApiRequestBody("application/json", typeof(TrackGeometryVm))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(GeometryScreenVm))]
    public Task<HttpResponseData> SaveOccurrenceGeometryScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "geometryScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => HandleGeometry(req, userId, occNo, true, ct);

    private async Task<HttpResponseData> HandleGeometry(HttpRequestData req, string userId, string occNo,
        bool save, CancellationToken ct)
    {
        try
        {
            var (occurrence, canWrite, auditUser) = await ResolveTrackAccess(req, userId, occNo, ct);
            if (save)
            {
                if (!canWrite) throw new UnauthorizedAccessException();
                var input = await req.ReadFromJsonAsync<TrackGeometryVm>(ct)
                    ?? throw new ArgumentException("Geometry details are required.");
                if (input.OCC_ID != occurrence.OccId || !string.Equals(input.OCC_NO, occurrence.OccNo, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Track identifiers do not match.");
                input.OCC_NO = occurrence.OccNo;
                await tracks.SaveGeometryScreenAsync(input, auditUser, ct);
            }
            var result = await tracks.GetGeometryScreenAsync(occurrence.OccId, occurrence.OccNo, ct);
            result.CanWrite = canWrite;
            return await Json(req, HttpStatusCode.OK, result, ct);
        }
        catch (UnauthorizedAccessException) { return await Json(req, HttpStatusCode.Forbidden, new { error = "Occurrence access is not permitted." }, ct); }
        catch (KeyNotFoundException ex) { return await Json(req, HttpStatusCode.NotFound, new { error = ex.Message }, ct); }
        catch (Exception ex) when (ex is ArgumentException or JsonException)
        { return await Json(req, HttpStatusCode.BadRequest, new { error = ex.Message }, ct); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unable to process track geometry details.");
            return await Json(req, HttpStatusCode.InternalServerError, new { error = "Unable to process track geometry details." }, ct);
        }
    }
}

using System.Net;
using System.Security.Claims;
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

public partial class TrackScreenFunction(ILogger<TrackScreenFunction> logger, TracksRepository tracks,
    SecurityRepository security, OccurrenceRepository occurrences, CassRepository cass)
{
    [Function(nameof(GetOccurrenceTrackScreen))]
    [OpenApiOperation(operationId: nameof(GetOccurrenceTrackScreen), tags: ["Tracks"])]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(TrackScreenVm))]
    public Task<HttpResponseData> GetOccurrenceTrackScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "trackScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, null, ct);

    [Function(nameof(SaveOccurrenceTrackScreen))]
    [OpenApiOperation(operationId: nameof(SaveOccurrenceTrackScreen), tags: ["Tracks"])]
    [OpenApiRequestBody("application/json", typeof(TrackVm))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(TrackScreenVm))]
    public Task<HttpResponseData> SaveOccurrenceTrackScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "trackScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => Handle(req, userId, occNo, "track", ct);

    [Function(nameof(MaintainOccurrenceInspection))]
    [OpenApiOperation(operationId: nameof(MaintainOccurrenceInspection), tags: ["Tracks"])]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(TrackScreenVm))]
    public Task<HttpResponseData> MaintainOccurrenceInspection(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", "delete", Route = "trackScreen/{userId}/{occNo}/inspections/{sequence:int}")] HttpRequestData req,
        string userId, string occNo, int sequence, CancellationToken ct) =>
        Handle(req, userId, occNo, req.Method.Equals("DELETE", StringComparison.OrdinalIgnoreCase) ? "delete" : "inspection", ct, sequence);

    private async Task<HttpResponseData> Handle(HttpRequestData req, string userId, string occNo,
        string? action, CancellationToken ct, int sequence = 0)
    {
        try
        {
            var (occurrence, canWrite, auditUser) = await ResolveTrackAccess(req, userId, occNo, ct);
            if (action is not null)
            {
                if (!canWrite) throw new UnauthorizedAccessException();
                TrackInspectionSaveVm? inspection = null;
                TrackVm input;
                if (action == "inspection")
                {
                    inspection = await req.ReadFromJsonAsync<TrackInspectionSaveVm>(ct)
                        ?? throw new ArgumentException("Inspection details are required.");
                    input = inspection.Track ?? throw new ArgumentException("Track details are required.");
                    if (inspection.Inspection is null || inspection.Inspection.OCC_ID != occurrence.OccId ||
                        inspection.Inspection.TRACK_INSPECT_SEQ != sequence) throw new ArgumentException("Inspection identifiers do not match.");
                }
                else input = await req.ReadFromJsonAsync<TrackVm>(ct) ?? throw new ArgumentException("Track details are required.");
                if (input.OCC_ID != occurrence.OccId || !string.Equals(input.OCC_NO, occurrence.OccNo, StringComparison.OrdinalIgnoreCase) ||
                    sequence < 0 || (action == "delete" && sequence == 0)) throw new ArgumentException("Track identifiers do not match.");
                input.OCC_NO = occurrence.OccNo;
                if (action == "inspection") await tracks.SaveTrackInspectionAsync(inspection!, sequence, auditUser, ct);
                else if (action == "delete") await tracks.DeleteTrackInspectionAsync(input, sequence, auditUser, ct);
                else await tracks.SaveTrackScreenAsync(input, auditUser, ct);
            }
            var result = await tracks.GetTrackScreenAsync(occurrence.OccId, occurrence.OccNo, ct);
            result.CanWrite = canWrite;
            // Legacy Track rules 80–87 and 93 apply at close-out, not before release to IIC.
            var closeoutRulesApply = await occurrences.GetOccurrenceStatusAsync(null, occurrence.ToEntity())
                == nameof(TSB.RODS.Data.Enumerations.Enums.OccurrenceState.Close);
            result.TrackRequired = closeoutRulesApply && occurrence.OccTypeId != 2;
            result.InspectionRequired = result.TrackRequired && occurrence.ClassId is 2 or 3 or 4;
            result.RequiredTrackTypes = result.TrackRequired ? occurrence.AccIncTypeId switch
            {
                29 or 30 or 52 => [1],
                31 or 32 or 49 or 54 => [2, 3],
                _ => []
            } : [];
            return await Json(req, HttpStatusCode.OK, result, ct);
        }
        catch (UnauthorizedAccessException) { return await Json(req, HttpStatusCode.Forbidden, new { error = "Occurrence access is not permitted." }, ct); }
        catch (KeyNotFoundException ex) { return await Json(req, HttpStatusCode.NotFound, new { error = ex.Message }, ct); }
        catch (Exception ex) when (ex is ArgumentException or JsonException)
        { return await Json(req, HttpStatusCode.BadRequest, new { error = ex.Message }, ct); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unable to process track details.");
            return await Json(req, HttpStatusCode.InternalServerError, new { error = "Unable to process track details." }, ct);
        }
    }

    [Function(nameof(GetOccurrenceTiePlateScreen))]
    [OpenApiOperation(operationId: nameof(GetOccurrenceTiePlateScreen), tags: ["Tracks"])]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(TiePlateScreenVm))]
    public Task<HttpResponseData> GetOccurrenceTiePlateScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "tiePlateScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => HandleTiePlate(req, userId, occNo, false, ct);

    [Function(nameof(SaveOccurrenceTiePlateScreen))]
    [OpenApiOperation(operationId: nameof(SaveOccurrenceTiePlateScreen), tags: ["Tracks"])]
    [OpenApiRequestBody("application/json", typeof(TiePlateVm))]
    [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(TiePlateScreenVm))]
    public Task<HttpResponseData> SaveOccurrenceTiePlateScreen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "tiePlateScreen/{userId}/{occNo}")] HttpRequestData req,
        string userId, string occNo, CancellationToken ct) => HandleTiePlate(req, userId, occNo, true, ct);

    private async Task<HttpResponseData> HandleTiePlate(HttpRequestData req, string userId, string occNo,
        bool save, CancellationToken ct)
    {
        try
        {
            var (occurrence, canWrite, auditUser) = await ResolveTrackAccess(req, userId, occNo, ct);
            if (save)
            {
                if (!canWrite) throw new UnauthorizedAccessException();
                var input = await req.ReadFromJsonAsync<TiePlateVm>(ct)
                    ?? throw new ArgumentException("Tie and turnout details are required.");
                if (input.OCC_ID != occurrence.OccId || !string.Equals(input.OCC_NO, occurrence.OccNo, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Track identifiers do not match.");
                input.OCC_NO = occurrence.OccNo;
                await tracks.SaveTiePlateScreenAsync(input, auditUser, ct);
            }
            var result = await tracks.GetTiePlateScreenAsync(occurrence.OccId, occurrence.OccNo, ct);
            result.OccDt = occurrence.OccDt;
            result.CanWrite = canWrite;
            return await Json(req, HttpStatusCode.OK, result, ct);
        }
        catch (UnauthorizedAccessException) { return await Json(req, HttpStatusCode.Forbidden, new { error = "Occurrence access is not permitted." }, ct); }
        catch (KeyNotFoundException ex) { return await Json(req, HttpStatusCode.NotFound, new { error = ex.Message }, ct); }
        catch (Exception ex) when (ex is ArgumentException or JsonException)
        { return await Json(req, HttpStatusCode.BadRequest, new { error = ex.Message }, ct); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unable to process tie and turnout details.");
            return await Json(req, HttpStatusCode.InternalServerError, new { error = "Unable to process tie and turnout details." }, ct);
        }
    }

    private async Task<(OccurrenceVm Occurrence, bool CanWrite, string AuditUser)> ResolveTrackAccess(
        HttpRequestData req, string userId, string occNo, CancellationToken ct)
    {
        var identity = req.Identities.FirstOrDefault(i => i.IsAuthenticated);
        var authenticatedUser = identity?.FindFirst("preferred_username")?.Value
            ?? identity?.FindFirst(ClaimTypes.Upn)?.Value ?? identity?.FindFirst(ClaimTypes.Email)?.Value ?? identity?.Name;
        if ((identity is not null && string.IsNullOrWhiteSpace(authenticatedUser)) ||
            string.IsNullOrWhiteSpace(authenticatedUser ?? userId)) throw new UnauthorizedAccessException();
        var user = await security.GetCurrentUser(authenticatedUser ?? userId, ct);
        var userClass = (RodsUserClass)user.RODSUserClass;
        if (userClass is not (RodsUserClass.RODS_ADMIN or RodsUserClass.RODS_USERS)) throw new UnauthorizedAccessException();
        if (string.IsNullOrWhiteSpace(occNo) || occNo.Length > 20) throw new ArgumentException("An occurrence number is required.");
        var occurrence = await occurrences.GetOccurrenceAsync(occNo, userClass, ct)
            ?? throw new KeyNotFoundException("Occurrence not found.");
        var canWrite = userClass == RodsUserClass.RODS_ADMIN;
        if (!canWrite && occurrence.CloseoutIicDt is null && user.CASSIndividualID.HasValue)
        {
            var roles = (await cass.GetBusinessFunctionsAsync()).Where(f =>
                string.Equals(f.BusinessFunctionName, "Write", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(f.InvestigationRoleScope, "OCC", StringComparison.OrdinalIgnoreCase)).ToList();
            var memberships = (await cass.GetIndividualInvestigationsAsync(user.CASSIndividualID.Value))
                .Where(i => string.Equals(i.OccNo, occurrence.OccNo, StringComparison.OrdinalIgnoreCase)).ToList();
            canWrite = roles.Any(r => memberships.Any(m => r.InvestigationRoleName == TSB.RODS.Data.Enums.ROLE_TEAM_MEMBER ||
                string.Equals(r.InvestigationRoleName, m.TeamRoleName, StringComparison.OrdinalIgnoreCase)));
        }
        var auditUser = user.UserID.Replace("TSB\\", "", StringComparison.OrdinalIgnoreCase).ToUpperInvariant();
        return (occurrence, canWrite, auditUser[..Math.Min(10, auditUser.Length)]);
    }

    private static async Task<HttpResponseData> Json(HttpRequestData req, HttpStatusCode status, object body, CancellationToken ct)
    {
        var response = req.CreateResponse(status);
        await response.WriteAsJsonAsync(body, ct);
        response.StatusCode = status;
        return response;
    }
}

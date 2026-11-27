using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using TSB.RODS.Data.OpenAPIs.CASS;
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;
using static TSB.RODS.Data.Enumerations.Enums;

namespace RODS.Functions.Functions
{
    public class NotificationDetailsFunction
    {
        private readonly ILogger<NotificationDetailsFunction> _logger;
        private readonly NotificationDetailsRepository _notificationDetailsRepository;
        private readonly CassRepository _cassRepository;
        private readonly SecurityRepository _security;
        private readonly TSB.RODS.Data.Repositories.OccurrenceRepository _occurrences;

        public NotificationDetailsFunction(ILogger<NotificationDetailsFunction> logger, NotificationDetailsRepository notificationDetailsRepository, CassRepository cassRepository,
            SecurityRepository security, TSB.RODS.Data.Repositories.OccurrenceRepository occurrences)
        {
            _logger = logger;
            _notificationDetailsRepository = notificationDetailsRepository;
            _cassRepository = cassRepository;
            _security = security;
            _occurrences = occurrences;
        }

        [Function(nameof(GetNotificationDetails))]
        [OpenApiOperation(operationId: nameof(GetNotificationDetails), tags: ["NotificationDetails"])]
        [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(OccurrenceVm))]
        public Task<HttpResponseData> GetNotificationDetails(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "notificationdetails/{userId}/{occNo}")] HttpRequestData req,
            string userId, string occNo, CancellationToken cancellationToken) =>
            WithOccurrence(req, userId, occNo, async (user, occurrence, canWrite) => new
            {
                occurrence.OccId, occurrence.OccNo, occurrence.OccDt, CanWrite = canWrite,
                InvestigationTeam = await _notificationDetailsRepository.GetInvestgationTeamByOccIdAsync(occurrence.OccId)
            }, false, cancellationToken);

        [Function(nameof(GetInvestgationTeamByOccId))]
        [OpenApiOperation(operationId: nameof(GetInvestgationTeamByOccId), tags: ["NotificationDetails"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(InvestigationTeamVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<InvestigationTeamVm> GetInvestgationTeamByOccId([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "notificationdetails/investgationTeam/{occId}")] HttpRequestData req, int occId)

        {
            return await _notificationDetailsRepository.GetInvestgationTeamByOccIdAsync(occId);
        }

        [Function(nameof(GetInvestTeamOtherRPTByOccId))]
        [OpenApiOperation(operationId: nameof(GetInvestTeamOtherRPTByOccId), tags: ["NotificationDetails"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<InvestTeamOtheRPTVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<InvestTeamOtheRPTVm>> GetInvestTeamOtherRPTByOccId([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "notificationdetails/investTeamOtherRPT/{occId}")] HttpRequestData req, int occId)

        {
            return await _notificationDetailsRepository.GetInvestTeamOtherRPTByOccIdAsync(occId);
        }

        [Function(nameof(GetReportTakenByUsers))]
        [OpenApiOperation(operationId: nameof(GetReportTakenByUsers), tags: ["NotificationDetails"])]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<Individual>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<Individual>> GetReportTakenByUsers([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "notificationdetails/GetReportTakenByUsers")] HttpRequestData req)

        {
            return await _cassRepository.GetReportTakenByUsersAsync();
        }

        [Function(nameof(UpdateNotificationDetailsAsync))]
        [OpenApiOperation(operationId: nameof(UpdateNotificationDetailsAsync), tags: ["NotificationDetails"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(OccurrenceVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<HttpResponseData> UpdateNotificationDetailsAsync([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "notificationdetails")] HttpRequestData req,
            CancellationToken cancellationToken)
        {
            try
            {
                var input = await req.ReadFromJsonAsync<OccurrenceVm>(cancellationToken)
                    ?? throw new ArgumentException("Notification details are required.");
                return await WithOccurrence(req, req.Query["userId"] ?? "", input.OccNo, async (user, occurrence, _) =>
                {
                    if (input.OccId != occurrence.OccId) throw new ArgumentException("Occurrence identifiers do not match.");
                    var team = input.InvestigationTeam ?? throw new ArgumentException("Notification details are required.");
                    var previous = await _notificationDetailsRepository.GetInvestgationTeamByOccIdAsync(occurrence.OccId);
                    var eligible = await _cassRepository.GetReportTakenByUsersAsync();
                    var reporter = eligible.FirstOrDefault(i => i.IndividualID == team.ReportTakenByCassIndId);
                    if (reporter is null && team.ReportTakenByCassIndId.HasValue &&
                        team.ReportTakenByCassIndId == previous?.ReportTakenByCassIndId)
                        reporter = await _cassRepository.GetUserByIndividualIDAsync(team.ReportTakenByCassIndId.Value.ToString());
                    if (reporter is not null && string.IsNullOrWhiteSpace(reporter.WindowsID))
                        reporter = await _cassRepository.GetUserByIndividualIDAsync(reporter.IndividualID.ToString());
                    if (reporter is null || string.IsNullOrWhiteSpace(reporter.WindowsID))
                        throw new ArgumentException("Select an eligible Report Taken By user.");
                    team.ReportTakenByCassWindowsId = reporter.WindowsID;
                    team.LastUpdateUser = user.UserID.Replace("TSB\\", "", StringComparison.OrdinalIgnoreCase).ToUpperInvariant();
                    team.LastUpdateUser = team.LastUpdateUser[..Math.Min(10, team.LastUpdateUser.Length)];
                    return await _notificationDetailsRepository.UpdateNotifDetailsAsync(input);
                }, true, cancellationToken);
            }
            catch (Exception ex) when (ex is ArgumentException or JsonException)
            {
                return await JsonResponse(req, HttpStatusCode.BadRequest, new { error = ex.Message }, cancellationToken);
            }
        }

        [Function(nameof(GetOccurrenceOverviewAccess))]
        [OpenApiOperation(operationId: nameof(GetOccurrenceOverviewAccess), tags: ["Occurrences"])]
        [OpenApiParameter(name: "userId", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiParameter(name: "occNo", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(OccurrenceOverviewAccess))]
        [OpenApiResponseWithoutBody(HttpStatusCode.Forbidden)]
        [OpenApiResponseWithoutBody(HttpStatusCode.NotFound)]
        public Task<HttpResponseData> GetOccurrenceOverviewAccess(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/Overview/{userId}/{occNo}/access")] HttpRequestData req,
            string userId, string occNo, CancellationToken ct) =>
            WithOccurrence(req, userId, occNo, async (user, occurrence, canWrite) =>
                new OccurrenceOverviewAccess(canWrite,
                    canWrite || await CanEditClosedOverviewTypesAsync(user, occurrence, ct)), false, ct, overview: true);

        [Function(nameof(GetOverviewContributingCauses))]
        [OpenApiOperation(operationId: nameof(GetOverviewContributingCauses), tags: ["Occurrences"])]
        [OpenApiParameter(name: "userId", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiParameter(name: "occNo", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(List<int>))]
        [OpenApiResponseWithoutBody(HttpStatusCode.Forbidden)]
        [OpenApiResponseWithoutBody(HttpStatusCode.NotFound)]
        public Task<HttpResponseData> GetOverviewContributingCauses(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/Overview/{userId}/{occNo}/contributing-causes")] HttpRequestData req,
            string userId, string occNo, CancellationToken ct) =>
            WithOccurrence(req, userId, occNo, async (user, occurrence, canWrite) =>
                await _occurrences.GetContributingCauseIdsAsync(occurrence.OccId, ct), false, ct);

        [Function(nameof(SaveOccurrenceOverview))]
        [OpenApiOperation(operationId: nameof(SaveOccurrenceOverview), tags: ["Occurrences"],
            Description = "All overview properties must be present. Occurrence type, activity, train count, subdivision owner, name and mileage, province, station, nearest location and total rolling stock are required. Accident/incident type is required except for voluntary occurrences; train collision type is required for collision types 29, 31, 33 and 49. Primary and contributing causes must differ. ContributingCauseChange is optional and saves an add, removal or replacement with the overview. Saving deletes crossing, crossing vehicle, warning device and trespasser records according to the accident/incident type and subdivision rules.")]
        [OpenApiParameter(name: "userId", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiParameter(name: "occNo", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiRequestBody("application/json", typeof(UpdateOccurrenceOverviewRequest), Required = true)]
        [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(bool))]
        [OpenApiResponseWithoutBody(HttpStatusCode.BadRequest)]
        [OpenApiResponseWithoutBody(HttpStatusCode.Forbidden)]
        [OpenApiResponseWithoutBody(HttpStatusCode.NotFound)]
        public Task<HttpResponseData> SaveOccurrenceOverview(
            [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "Occurrence/Overview/{userId}/{occNo}")] HttpRequestData req,
            string userId, string occNo, CancellationToken ct) =>
            WithOccurrence(req, userId, occNo, async (user, occurrence, canWrite) =>
            {
                var input = await req.ReadFromJsonAsync<UpdateOccurrenceOverviewRequest>(ct)
                    ?? throw new ArgumentException("Occurrence overview is required.");
                var auditUser = user.UserID.Replace("TSB\\", "", StringComparison.OrdinalIgnoreCase).ToUpperInvariant();
                auditUser = auditUser[..Math.Min(10, auditUser.Length)];
                await _occurrences.UpdateOccurrenceOverviewAsync(occurrence.OccId, input, auditUser,
                    (RodsUserClass)user.RODSUserClass != RodsUserClass.RODS_ADMIN, ct);
                return true;
            }, true, ct, overview: true);

        [Function(nameof(SaveClosedOccurrenceTypes))]
        [OpenApiOperation(operationId: nameof(SaveClosedOccurrenceTypes), tags: ["Occurrences"],
            Description = "Updates only occurrence and accident/incident types for the occurrence's IIC or regional manager after closeout. Changing accident/incident type also deletes inapplicable crossing, warning device, vehicle and trespasser details.")]
        [OpenApiParameter(name: "userId", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiParameter(name: "occNo", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiRequestBody("application/json", typeof(UpdateClosedOccurrenceTypesRequest), Required = true)]
        [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(bool))]
        [OpenApiResponseWithoutBody(HttpStatusCode.BadRequest)]
        [OpenApiResponseWithoutBody(HttpStatusCode.Forbidden)]
        [OpenApiResponseWithoutBody(HttpStatusCode.NotFound)]
        public Task<HttpResponseData> SaveClosedOccurrenceTypes(
            [HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "Occurrence/Overview/{userId}/{occNo}/types")] HttpRequestData req,
            string userId, string occNo, CancellationToken ct) =>
            WithOccurrence(req, userId, occNo, async (user, occurrence, canWrite) =>
            {
                if (!await CanEditClosedOverviewTypesAsync(user, occurrence, ct)) throw new UnauthorizedAccessException();
                var input = await req.ReadFromJsonAsync<UpdateClosedOccurrenceTypesRequest>(ct)
                    ?? throw new ArgumentException("Occurrence types are required.");
                var auditUser = user.UserID.Replace("TSB\\", "", StringComparison.OrdinalIgnoreCase).ToUpperInvariant();
                auditUser = auditUser[..Math.Min(10, auditUser.Length)];
                await _occurrences.UpdateClosedOccurrenceTypesAsync(occurrence.OccId, input, auditUser, ct);
                return true;
            }, false, ct, overview: true);

        private async Task<bool> CanEditClosedOverviewTypesAsync(
            RodsCurrentUser user, OccurrenceVm occurrence, CancellationToken cancellationToken)
        {
            if (occurrence.CloseoutIicDt is null || occurrence.CloseoutIicDt >= DateTime.Now ||
                !user.CASSIndividualID.HasValue) return false;
            var memberships = await _cassRepository.GetIndividualInvestigationsAsync(user.CASSIndividualID.Value, null, cancellationToken);
            return memberships.Any(m => string.Equals(m.OccNo, occurrence.OccNo, StringComparison.OrdinalIgnoreCase) &&
                (string.Equals(m.TeamRoleName, "IIC", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(m.TeamRoleName, "Manager - Regional", StringComparison.OrdinalIgnoreCase)));
        }

        private async Task<HttpResponseData> WithOccurrence(HttpRequestData req, string userId, string occNo,
            Func<RodsCurrentUser, OccurrenceVm, bool, Task<object>> action, bool writing, CancellationToken cancellationToken,
            bool overview = false)
        {
            try
            {
                var identity = req.Identities.FirstOrDefault(i => i.IsAuthenticated);
                var authenticatedUser = identity?.FindFirst("preferred_username")?.Value
                    ?? identity?.FindFirst(ClaimTypes.Upn)?.Value ?? identity?.FindFirst(ClaimTypes.Email)?.Value ?? identity?.Name;
                if ((identity is not null && string.IsNullOrWhiteSpace(authenticatedUser)) ||
                    string.IsNullOrWhiteSpace(authenticatedUser ?? userId)) throw new UnauthorizedAccessException();
                var user = await _security.GetCurrentUser(authenticatedUser ?? userId, cancellationToken);
                var userClass = (RodsUserClass)user.RODSUserClass;
                if (userClass is not (RodsUserClass.RODS_ADMIN or RodsUserClass.RODS_USERS)) throw new UnauthorizedAccessException();
                if (string.IsNullOrWhiteSpace(occNo) || occNo.Length > 20) throw new ArgumentException("An occurrence number is required.");
                var occurrence = await _occurrences.GetOccurrenceAsync(occNo, userClass, cancellationToken);
                if (occurrence is null) return await JsonResponse(req, HttpStatusCode.NotFound, new { error = "Occurrence not found." }, cancellationToken);
                var canWrite = userClass == RodsUserClass.RODS_ADMIN;
                if (!canWrite && (occurrence.CloseoutIicDt is null ||
                    (overview && occurrence.CloseoutIicDt >= DateTime.Now)) && user.CASSIndividualID.HasValue)
                {
                    var roles = (await _cassRepository.GetBusinessFunctionsAsync()).Where(f =>
                        string.Equals(f.BusinessFunctionName, "Write", StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(f.InvestigationRoleScope, "OCC", StringComparison.OrdinalIgnoreCase)).ToList();
                    var memberships = (await _cassRepository.GetIndividualInvestigationsAsync(user.CASSIndividualID.Value))
                        .Where(i => string.Equals(i.OccNo, occNo, StringComparison.OrdinalIgnoreCase)).ToList();
                    canWrite = roles.Any(r => memberships.Any(m =>
                        r.InvestigationRoleName == TSB.RODS.Data.Enums.ROLE_TEAM_MEMBER ||
                        string.Equals(r.InvestigationRoleName, m.TeamRoleName, StringComparison.OrdinalIgnoreCase)));
                }
                if (writing && !canWrite) throw new UnauthorizedAccessException();
                return await JsonResponse(req, HttpStatusCode.OK, await action(user, occurrence, canWrite), cancellationToken);
            }
            catch (UnauthorizedAccessException)
            {
                return await JsonResponse(req, HttpStatusCode.Forbidden, new { error = "Occurrence access is not permitted." }, cancellationToken);
            }
            catch (Exception ex) when (ex is ArgumentException or JsonException)
            {
                return await JsonResponse(req, HttpStatusCode.BadRequest, new { error = ex.Message }, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Unable to process notification details.");
                return await JsonResponse(req, HttpStatusCode.InternalServerError, new { error = "Unable to process notification details." }, cancellationToken);
            }
        }

        /// <summary>Indicates whether the user can edit all overview fields or only the occurrence types.</summary>
        public sealed record OccurrenceOverviewAccess(bool CanWrite, bool CanEditTypes);

        private static async Task<HttpResponseData> JsonResponse(HttpRequestData req, HttpStatusCode status, object body, CancellationToken cancellationToken)
        {
            var response = req.CreateResponse(status);
            await response.WriteAsJsonAsync(body, cancellationToken);
            response.StatusCode = status;
            return response;
        }
    }
}

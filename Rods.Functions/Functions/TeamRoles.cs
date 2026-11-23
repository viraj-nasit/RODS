using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using TSB.RODS.Data.OpenAPIs.CASS;
using System.Net;
using System.Security.Claims;
using SecurityRepository = TSB.RODS.Data.SecurityRepository;
using TSB.RODS.Data.Core;
using TSB.RODS.Data.Repositories;
using RodsUserClass = TSB.RODS.Data.RodsUserClass;

namespace RODS.Functions.Functions
{
    public class TeamRolesFunction
    {
        private readonly ILogger<TeamRolesFunction> _logger;
        private readonly OccurrenceRepository _occurrenceRepository;
        private readonly SubdivisionRepository _subdivisionRepository;
        private readonly SecurityRepository _security;
        private readonly CassRepository _cassRepository;

        public TeamRolesFunction(ILoggerFactory loggerFactory, OccurrenceRepository occurrenceRepository, SubdivisionRepository subdivisionRepository,
            SecurityRepository security, CassRepository cassRepository)
        {
            _logger = loggerFactory.CreateLogger<TeamRolesFunction>();
            _occurrenceRepository = occurrenceRepository;
            _subdivisionRepository = subdivisionRepository;
            _security = security;
            _cassRepository = cassRepository;
        }

        [Function(nameof(GetOccurrenceTeamRoles))]
        [OpenApiOperation(operationId: nameof(GetOccurrenceTeamRoles), tags: ["Team Roles"])]
        [OpenApiParameter(name: "userId", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiParameter(name: "occNo", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiResponseWithBody(HttpStatusCode.OK, "application/json", typeof(List<OccurrenceTeamMember>))]
        public async Task<HttpResponseData> GetOccurrenceTeamRoles(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "teamRoles/{userId}/{occNo}")] HttpRequestData req,
            string userId, string occNo, CancellationToken cancellationToken)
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
                if (string.IsNullOrWhiteSpace(occNo) || occNo.Length > 20)
                    return await JsonResponse(req, HttpStatusCode.BadRequest, new { error = "An occurrence number is required." }, cancellationToken);
                var occurrence = await _occurrenceRepository.GetOccurrenceAsync(occNo, userClass, cancellationToken);
                if (occurrence is null)
                    return await JsonResponse(req, HttpStatusCode.NotFound, new { error = "Occurrence not found." }, cancellationToken);
                var assignments = await _cassRepository.GetAllTeamMembersForOccAsync(occurrence.OccId);
                return await JsonResponse(req, HttpStatusCode.OK, assignments, cancellationToken);
            }
            catch (UnauthorizedAccessException)
            {
                return await JsonResponse(req, HttpStatusCode.Forbidden, new { error = "Occurrence access is not permitted." }, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Unable to load investigation roles.");
                return await JsonResponse(req, HttpStatusCode.InternalServerError, new { error = "Unable to load investigation roles." }, cancellationToken);
            }
        }

        private static async Task<HttpResponseData> JsonResponse(HttpRequestData req, HttpStatusCode status, object body, CancellationToken cancellationToken)
        {
            var response = req.CreateResponse(status);
            await response.WriteAsJsonAsync(body, cancellationToken);
            response.StatusCode = status;
            return response;
        }

        [Function(nameof(GetAllTeamMembersForOccAsync))]
        [OpenApiOperation(operationId: nameof(GetAllTeamMembersForOccAsync), tags: ["Team Roles"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = false, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<OccurrenceTeamMember>))]
        public async Task<IEnumerable<OccurrenceTeamMember>> GetAllTeamMembersForOccAsync([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "teamRoles/{occId}")] HttpRequestData req,
         int occId)
        {
            return await TSBUser.GetAllTeamMembersForOccAsync(occId);
        }

        [Function(nameof(UpdateOccurrenceTeamMember))]
        [OpenApiOperation(operationId: nameof(UpdateOccurrenceTeamMember), tags: ["Team Roles"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = false, Type = typeof(int))]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(OccurrenceTeamMember), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public bool UpdateOccurrenceTeamMember([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "teamRoles/{occId}")] HttpRequestData req,
      int occId, [FromBody] OccurrenceTeamMember teamMember)
        {
            return TSBUser.UpdateOccurrenceTeamMember(teamMember, occId, _logger);
        }
    }
}

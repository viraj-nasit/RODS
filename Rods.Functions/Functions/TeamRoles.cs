using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using TSB.RODS.Data.OpenAPIs.CASS;
using System.Net;
using TSB.RODS.Data.Core;
using TSB.RODS.Data.Repositories;

namespace RODS.Functions.Functions
{
    public class TeamRolesFunction
    {
        private readonly ILogger<TeamRolesFunction> _logger;
        private readonly OccurrenceRepository _occurrenceRepository;
        private readonly SubdivisionRepository _subdivisionRepository;

        public TeamRolesFunction(ILoggerFactory loggerFactory, OccurrenceRepository occurrenceRepository, SubdivisionRepository subdivisionRepository)
        {
            _logger = loggerFactory.CreateLogger<TeamRolesFunction>();
            _occurrenceRepository = occurrenceRepository;
            _subdivisionRepository = subdivisionRepository;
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

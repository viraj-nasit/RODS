using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using TSB.RODS.Data.OpenAPIs.CASS;
using System.Net;
using TSB.RODS.Data.Repositories;

namespace RODS.Functions.Functions
{
    public class TeamMemberFunction
    {
        private readonly ILogger _logger;
        private readonly TSBUserRepository _tsbUserRepository;

        public TeamMemberFunction(
            ILoggerFactory loggerFactory
            , TSBUserRepository tSBUserRepository)
        {
            _logger = loggerFactory.CreateLogger<TeamMemberFunction>();
            _tsbUserRepository = tSBUserRepository;
        }

        [Function(nameof(IsTeamMemberForOcc))]
        [OpenApiOperation(operationId: nameof(IsTeamMemberForOcc))]
        [OpenApiParameter(name: "occNo", In = ParameterLocation.Query, Required = true, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public bool IsTeamMemberForOcc(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "tsbUser/IsTeamMemberForOcc")] HttpRequestData req,
            string occNo)
        {
            return _tsbUserRepository.IsTeamMemberForOcc(occNo);
        }
    }
}

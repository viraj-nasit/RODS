using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Net;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;

namespace RODS.Functions.Functions
{
    public class EnviroConditionFunction
    {
        private readonly ILogger<EnviroConditionFunction> _logger;
        private readonly EnviroConditionRepository _enviroConditionRepository;

        public EnviroConditionFunction(ILoggerFactory loggerFactory, EnviroConditionRepository enviroConditionRepository)
        {
            _logger = loggerFactory.CreateLogger<EnviroConditionFunction>();
            _enviroConditionRepository = enviroConditionRepository;
        }



        #region enviro condition
        [Function(nameof(GetEnviroCondition))]
        [OpenApiOperation(operationId: nameof(GetEnviroCondition), tags: ["Environmental Condition"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(EnviroConditionVm))]
        public async Task<EnviroConditionVm?> GetEnviroCondition([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "enviro-condition/{OCC_ID}")] HttpRequestData req,
int OCC_ID)
        {
            return await _enviroConditionRepository.GetEnviroCondition(OCC_ID);
        }




        [Function(nameof(UpdateENVIRO_CONDITION))]
        [OpenApiOperation(operationId: nameof(UpdateENVIRO_CONDITION), tags: ["Environmental Condition"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(EnviroConditionVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateENVIRO_CONDITION([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "enviro-condition")] HttpRequestData req,
[FromBody] EnviroConditionVm ec)
        {
            return await _enviroConditionRepository.UpdateENVIRO_CONDITION(ec);
        }

        [Function(nameof(DeleteENVIRO_CONDITION))]
        [OpenApiOperation(operationId: nameof(DeleteENVIRO_CONDITION), tags: ["Environmental Condition"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> DeleteENVIRO_CONDITION([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "enviro-condition/{OCC_ID}")] HttpRequestData req,
int OCC_ID)
        {
            return await _enviroConditionRepository.DeleteENVIRO_CONDITION(OCC_ID);
        }
        #endregion


    }
}

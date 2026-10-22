using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Collections.Generic;
using System.Net;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;

namespace RODS.Functions.Functions
{
    public class OccEvacuationFunction
    {
        private readonly ILogger<OccEvacuationFunction> _logger;
        private readonly OccEvacuationRepository _occEvacuationRepository;

        public OccEvacuationFunction(ILogger<OccEvacuationFunction> logger, OccEvacuationRepository occEvacuationRepository)
        {
            _logger = logger;
            _occEvacuationRepository = occEvacuationRepository;
        }



        [Function(nameof(GetOccEvacuation))]
        [OpenApiOperation(operationId: nameof(GetOccEvacuation), tags: ["Area of Evacuation"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(OccEvacuationVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<OccEvacuationVm> GetOccEvacuation([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "evacuation/{occId:int}")] HttpRequestData req, int occId)
        {
            return await _occEvacuationRepository.GetOccEvacuation(occId);
        }

        [Function(nameof(GetEvacuationAgency))]
        [OpenApiOperation(operationId: nameof(GetEvacuationAgency), tags: ["Area of Evacuation"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EvacuationAgencyVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<EvacuationAgencyVm>> GetEvacuationAgency([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "evacuation-agency/{occId:int}")] HttpRequestData req, int occId)
        {
            return await _occEvacuationRepository.GetEvacuationAgency(occId);
        }

        [Function(nameof(UpdateOCC_EVACUATION))]
        [OpenApiOperation(operationId: nameof(UpdateOCC_EVACUATION), tags: ["Area of Evacuation"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(UpdateEvacuationVM), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateOCC_EVACUATION([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "evacuation")] HttpRequestData req,
        [FromBody] UpdateEvacuationVM evacuation)
        {
            return await _occEvacuationRepository.UpdateOCC_EVACUATION(evacuation.OccEvacuationVm, evacuation.EvacuationAgencyVmList);
        }


    }
}

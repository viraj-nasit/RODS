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
    public class CrossingsFunction
    {
        private readonly ILogger<CrossingsFunction> _logger;
        private readonly CrossingsRepository _crossingsRepository;

        public CrossingsFunction(ILogger<CrossingsFunction> logger, CrossingsRepository crossingsRepository)
        {
            _logger = logger;
            _crossingsRepository = crossingsRepository;
        }

        [Function(nameof(GetAwd))]
        [OpenApiOperation(operationId: nameof(GetAwd), tags: ["Crossings"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(AwdVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<AwdVm> GetAwd([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "crossings/awd/{occId:int}")] HttpRequestData req, int occId)
        {
            return await _crossingsRepository.GetAwdAsync(occId);
        }

        [Function(nameof(GetCrossing))]
        [OpenApiOperation(operationId: nameof(GetCrossing), tags: ["Crossings"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(CrossingVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<CrossingVm> GetCrossing([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "crossings/{occId:int}")] HttpRequestData req, int occId)
        {
            return await _crossingsRepository.GetCrossingAsync(occId);
        }

        [Function(nameof(GetCrossingVehicle))]
        [OpenApiOperation(operationId: nameof(GetCrossingVehicle), tags: ["Crossings"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(CrossingVehicleVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<CrossingVehicleVm> GetCrossingVehicle([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "crossings/vehicle/{occId:int}")] HttpRequestData req, int occId)
        {
            return await _crossingsRepository.GetCrossingVehicleAsync(occId);
        }

        [Function(nameof(GetTcLocationBySubdName))]
        [OpenApiOperation(operationId: nameof(GetTcLocationBySubdName), tags: ["Crossings"])]
        [OpenApiParameter(name: "subdNameDescEng", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<TcLocationVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<TcLocationVm>> GetTcLocationBySubdName([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "crossings/tcLocationBySubdName/{subdNameDescEng}")] HttpRequestData req, string subdNameDescEng)
        {
            return await _crossingsRepository.GetTcLocationAsync(subdNameDescEng);
        }

        [Function(nameof(GetTcLocationBySubdId))]
        [OpenApiOperation(operationId: nameof(GetTcLocationBySubdId), tags: ["Crossings"])]
        [OpenApiParameter(name: "subdNameId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<TcLocationVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<TcLocationVm>> GetTcLocationBySubdId([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "crossings/tcLocationBySubdId/{subdNameId:int}")] HttpRequestData req, int subdNameId)
        {
            return await _crossingsRepository.GetTcLocationAsync(subdNameId);
        }

        [Function(nameof(GetSubNameByOccId))]
        [OpenApiOperation(operationId: nameof(GetSubNameByOccId), tags: ["Crossings"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(SubdNameVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<SubdNameVm> GetSubNameByOccId([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "crossings/subNameByOccId/{occId}")] HttpRequestData req, int occId)
        {
            return await _crossingsRepository.GetSubNameByOccIdAsync(occId);
        }

        [Function(nameof(GetProductIDByUNNo))]
        [OpenApiOperation(operationId: nameof(GetProductIDByUNNo), tags: ["Crossings"])]
        [OpenApiParameter(name: "unNo", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<int?> GetProductIDByUNNo([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "crossings/productIDByUNNo/{unNo}")] HttpRequestData req, string unNo)
        {
            return await _crossingsRepository.GetProductIDByUNNoAsync(unNo);
        }

        [Function(nameof(GetUNNoByProductID))]
        [OpenApiOperation(operationId: nameof(GetUNNoByProductID), tags: ["Crossings"])]
        [OpenApiParameter(name: "prodId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<string?> GetUNNoByProductID([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "crossings/unnoByProductID/{prodId}")] HttpRequestData req, int prodId)
        {
            return await _crossingsRepository.GetUNNoByProductIDAsync(prodId);
        }

        [Function(nameof(UpdateAWD))]
        [OpenApiOperation(operationId: nameof(UpdateAWD), tags: ["Crossings"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(AwdVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateAWD([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "crossings/awd")] HttpRequestData req,
        [FromBody] AwdVm awd)
        {
            return await _crossingsRepository.UpdateAWDAsync(awd);
        }

        [Function(nameof(UpdateCrossing))]
        [OpenApiOperation(operationId: nameof(UpdateCrossing), tags: ["Crossings"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(CrossingVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateCrossing([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "crossings")] HttpRequestData req,
        [FromBody] CrossingVm crossing)
        {
            return await _crossingsRepository.UpdateCrossingAsync(crossing);
        }

        [Function(nameof(UpdateCrossingVehicle))]
        [OpenApiOperation(operationId: nameof(UpdateCrossingVehicle), tags: ["Crossings"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(CrossingVehicleVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateCrossingVehicle([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "crossings/vehicle")] HttpRequestData req,
        [FromBody] CrossingVehicleVm vehicle)
        {
            return await _crossingsRepository.UpdateCrossingVehicleAsync(vehicle);
        }
    }
}

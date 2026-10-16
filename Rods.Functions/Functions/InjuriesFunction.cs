using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using TSB.RODS.Data.OpenAPIs.CASS;
using System.Net;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;

namespace RODS.Functions.Functions
{
    public class InjuriesFunction
    {
        private readonly ILogger<InjuriesFunction> _logger;
        private readonly InjuriesRepository _injuriesRepository;

        public InjuriesFunction(ILoggerFactory loggerFactory, InjuriesRepository injuriesRepository)
        {
            _logger = loggerFactory.CreateLogger<InjuriesFunction>();
            _injuriesRepository = injuriesRepository;
        }


        [Function(nameof(GetOffTrainInjuries))]
        [OpenApiOperation(operationId: nameof(GetOffTrainInjuries), tags: ["Injuries"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(OffTrainInjuriesVm))]
        public async Task<OffTrainInjuriesVm?> GetOffTrainInjuries([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "injuries/off-train/{OCC_ID}")] HttpRequestData req,
int OCC_ID)
        {
            return await _injuriesRepository.GetOffTrainInjuries(OCC_ID);
        }


        [Function(nameof(GetOnTrainInjuries))]
        [OpenApiOperation(operationId: nameof(GetOnTrainInjuries), tags: ["Injuries"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(OnTrainInjuriesVm))]
        public async Task<OnTrainInjuriesVm?> GetOnTrainInjuries([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "injuries/on-train/{OCC_ID}/{TRAIN_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ)
        {
            return await _injuriesRepository.GetOnTrainInjuries(OCC_ID, TRAIN_SEQ);
        }

        [Function(nameof(GetTotalInjuries))]
        [OpenApiOperation(operationId: nameof(GetTotalInjuries), tags: ["Injuries"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(TotalInjuriesVm))]
        public async Task<TotalInjuriesVm?> GetTotalInjuries([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "injuries/total/{OCC_ID}")] HttpRequestData req,
int OCC_ID)
        {
            return await _injuriesRepository.GetTotalInjuries(OCC_ID);
        }

        [Function(nameof(UpdateOffTrainInjuries))]
        [OpenApiOperation(operationId: nameof(UpdateOffTrainInjuries), tags: ["Injuries"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(OffTrainInjuriesVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateOffTrainInjuries([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "injuries/off-train")] HttpRequestData req,
      [FromBody] OffTrainInjuriesVm offTrainInjuries)
        {
            return await _injuriesRepository.UpdateOffTrainInjuries(offTrainInjuries);
        }

        [Function(nameof(UpdateOnTrainInjuries))]
        [OpenApiOperation(operationId: nameof(UpdateOnTrainInjuries), tags: ["Injuries"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(OnTrainInjuriesVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateOnTrainInjuries([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "injuries/on-train")] HttpRequestData req,
     [FromBody] OnTrainInjuriesVm onTrainInjuriesVm)
        {
            return await _injuriesRepository.UpdateOnTrainInjuries(onTrainInjuriesVm);
        }
    }
}

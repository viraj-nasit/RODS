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
    public class ComponentFunction
    {
        private readonly ILogger<ComponentFunction> _logger;
        private readonly ComponentsRepository _componentsRepository;

        public ComponentFunction(ILoggerFactory loggerFactory, ComponentsRepository componentsRepository)
        {
            _logger = loggerFactory.CreateLogger<ComponentFunction>();
            _componentsRepository = componentsRepository;
        }


        #region component

        [Function(nameof(GetComponents))]
        [OpenApiOperation(operationId: nameof(GetComponents), tags: ["Component"])]
        [OpenApiParameter(name: "OccId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ComponentVm>))]
        public async Task<IEnumerable<ComponentVm>> GetComponents([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "component/{OccId}")] HttpRequestData req,
    int OccId)
        {
            return await _componentsRepository.GetComponents(OccId);
        }

        [Function(nameof(GetComponent))]
        [OpenApiOperation(operationId: nameof(GetComponent), tags: ["Component"])]
        [OpenApiParameter(name: "OccId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "ComponentSeq", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(ComponentVm))]
        public async Task<ComponentVm?> GetComponent([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "component/{OccId}/{ComponentSeq}")] HttpRequestData req,
        int OccId, int ComponentSeq)
        {
            return await _componentsRepository.GetComponent(OccId, ComponentSeq);
        }

        [Function(nameof(InsertCOMPONENT))]
        [OpenApiOperation(operationId: nameof(InsertCOMPONENT), tags: ["Component"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ComponentVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> InsertCOMPONENT([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "component")] HttpRequestData req,
[FromBody] ComponentVm c)
        {
            return await _componentsRepository.InsertCOMPONENT(c);
        }

        [Function(nameof(UpdateCOMPONENT))]
        [OpenApiOperation(operationId: nameof(UpdateCOMPONENT), tags: ["Component"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ComponentVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateCOMPONENT([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "component")] HttpRequestData req,
[FromBody] ComponentVm c)
        {
            return await _componentsRepository.UpdateCOMPONENT(c);
        }

        [Function(nameof(DeleteComponent))]
        [OpenApiOperation(operationId: nameof(DeleteComponent), tags: ["Component"])]
        [OpenApiParameter(name: "OccId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "ComponentSeq", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> DeleteComponent([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "component/{OccId}/{ComponentSeq}")] HttpRequestData req,
 int OccId, int ComponentSeq)
        {
            return await _componentsRepository.DeleteCOMPONENT(OccId, ComponentSeq);
        }
        #endregion


    }
}

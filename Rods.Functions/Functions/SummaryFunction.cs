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
    public class SummaryFunction
    {
        private readonly ILogger<SummaryFunction> _logger;
        private readonly SummaryRepository _summaryRepository;

        public SummaryFunction(ILogger<SummaryFunction> logger, SummaryRepository summaryRepository)
        {
            _logger = logger;
            _summaryRepository = summaryRepository;
        }

        [Function(nameof(GetPropertyDamage))]
        [OpenApiOperation(operationId: nameof(GetPropertyDamage), tags: ["Summary"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "propDmgSeq", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(PropertyDamageVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<PropertyDamageVm> GetPropertyDamage([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "Summary/propertyDamage/{occId:int}/{propDmgSeq:int}")] HttpRequestData req, int occId, int propDmgSeq)
        {
            return await _summaryRepository.GetPropertyDamageAsync(occId, propDmgSeq);
        }

        [Function(nameof(GetPropertyDamages))]
        [OpenApiOperation(operationId: nameof(GetPropertyDamages), tags: ["Summary"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<PropertyDamageListVm>))]
        public async Task<List<PropertyDamageListVm>> GetPropertyDamages([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "Summary/propertyDamages/{occId:int}")] HttpRequestData req, int occId)
        {
            return await _summaryRepository.GetPropertyDamagesAsync(occId);
        }

        [Function(nameof(SaveSummary))]
        [OpenApiOperation(operationId: nameof(SaveSummary), tags: ["Summary"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(SummaryUpdateVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> SaveSummary([HttpTrigger(AuthorizationLevel.Anonymous, "put",
            Route = "Summary/{occId:int}")] HttpRequestData req, int occId, [FromBody] SummaryUpdateVm update)
        {
            return await _summaryRepository.SaveSummaryAsync(occId, update);
        }

        [Function(nameof(GetPropertyTypeById))]
        [OpenApiOperation(operationId: nameof(GetPropertyTypeById), tags: ["Summary"])]
        [OpenApiParameter(name: "propId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(PropertyTypeVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<PropertyTypeVm> GetPropertyTypeById([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "Summary/propertyType/{propId:int}")] HttpRequestData req, int propId)
        {
            return await _summaryRepository.GetPropertyTypeByIdAsync(propId);
        }

        [Function(nameof(GetDamageLevelById))]
        [OpenApiOperation(operationId: nameof(GetDamageLevelById), tags: ["Summary"])]
        [OpenApiParameter(name: "dmgLvlId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(DamageLevelVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<DamageLevelVm> GetDamageLevelById([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "Summary/damageLevel/{dmgLvlId:int}")] HttpRequestData req, int dmgLvlId)
        {
            return await _summaryRepository.GetDamageLevelByIdAsync(dmgLvlId);
        }

        [Function(nameof(AddPropertyDamage))]
        [OpenApiOperation(operationId: nameof(AddPropertyDamage), tags: ["Summary"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(PropertyDamageVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddPropertyDamage([HttpTrigger(AuthorizationLevel.Anonymous, "post",
            Route = "Summary/propertyDamage")] HttpRequestData req, [FromBody] PropertyDamageVm propDmg)
        {
            return await _summaryRepository.AddPropertyDamageAsync(propDmg);
        }

        [Function(nameof(UpdatePropertyDamage))]
        [OpenApiOperation(operationId: nameof(UpdatePropertyDamage), tags: ["Summary"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(PropertyDamageVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdatePropertyDamage([HttpTrigger(AuthorizationLevel.Anonymous, "put",
            Route = "Summary/propertyDamage")] HttpRequestData req, [FromBody] PropertyDamageVm propDmg)
        {
            return await _summaryRepository.UpdatePropertyDamageAsync(propDmg);
        }

        [Function(nameof(DeletePropertyDamage))]
        [OpenApiOperation(operationId: nameof(DeletePropertyDamage), tags: ["Summary"])]
        [OpenApiParameter(name: "occId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "propDmgSeq", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> DeletePropertyDamage([HttpTrigger(AuthorizationLevel.Anonymous, "delete",
            Route = "Summary/propertyDamage/{occId:int}/{propDmgSeq:int}")] HttpRequestData req, int occId, int propDmgSeq)
        {
            return await _summaryRepository.DeletePropertyDamageAsync(occId, propDmgSeq);
        }
    }
}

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
    public class TrespasserFunction
    {
        private readonly ILogger<TrespasserFunction> _logger;
        private readonly TrespasserRepository _trespasserRepository;

        public TrespasserFunction(ILoggerFactory loggerFactory, TrespasserRepository trespasserRepository)
        {
            _logger = loggerFactory.CreateLogger<TrespasserFunction>();
            _trespasserRepository = trespasserRepository;
        }


        [Function(nameof(GetTrespasserList))]
        [OpenApiOperation(operationId: nameof(GetTrespasserList), tags: ["Trespasser"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrespasserListVm>))]
        public async Task<IEnumerable<TrespasserListVm>> GetTrespasserList([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "trespasser-list/{OCC_ID}")] HttpRequestData req,
int OCC_ID)
        {
            return await _trespasserRepository.GetTrespasserList(OCC_ID);
        }

        [Function(nameof(GetTrespasser))]
        [OpenApiOperation(operationId: nameof(GetTrespasser), tags: ["Trespasser"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(TrespasserVm))]
        public async Task<TrespasserVm> GetTrespasser([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "trespasser/{OCC_ID}")] HttpRequestData req,
int OCC_ID)
        {
            return await _trespasserRepository.GetTrespasser(OCC_ID);
        }


        [Function(nameof(UpdateTRESPASSER))]
        [OpenApiOperation(operationId: nameof(UpdateTRESPASSER), tags: ["Trespasser"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrespasserVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateTRESPASSER([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "trespasser")] HttpRequestData req,
     [FromBody] TrespasserVm trespasser)
        {
            return await _trespasserRepository.UpdateTRESPASSER(trespasser);
        }

        [Function(nameof(InsertTRESPASSER_LIST))]
        [OpenApiOperation(operationId: nameof(InsertTRESPASSER_LIST), tags: ["Trespasser"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrespasserListVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> InsertTRESPASSER_LIST([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "trespasser-list")] HttpRequestData req,
     [FromBody] TrespasserListVm trespasser)
        {
            return await _trespasserRepository.InsertTRESPASSER_LIST(trespasser);
        }


        [Function(nameof(UpdateTRESPASSER_LIST))]
        [OpenApiOperation(operationId: nameof(UpdateTRESPASSER_LIST), tags: ["Trespasser"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrespasserListVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateTRESPASSER_LIST([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "trespasser-list")] HttpRequestData req,
     [FromBody] TrespasserListVm trespasser)
        {
            return await _trespasserRepository.UpdateTRESPASSER_LIST(trespasser);
        }

        [Function(nameof(DeleteTRESPASSER_LIST))]
        [OpenApiOperation(operationId: nameof(DeleteTRESPASSER_LIST), tags: ["Trespasser"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRESPASSER_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> DeleteTRESPASSER_LIST([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "trespasser-list/{OCC_ID}/{TRESPASSER_SEQ}")] HttpRequestData req,
int OCC_ID, int TRESPASSER_SEQ)
        {
            return await _trespasserRepository.DeleteTRESPASSER_LIST(OCC_ID, TRESPASSER_SEQ);
        }

    }
}

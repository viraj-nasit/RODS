using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using TSB.RODS.Data;
using TSB.RODS.Functions.Models;
using static TSB.RODS.Data.Enums;

namespace RODS.Functions
{
    public class LookupsFunction
    {
        private readonly ILogger _logger;
        private readonly RodsDbContext _db;
        private readonly LookupsRepository _lookupsRepository;

        public LookupsFunction(
            ILoggerFactory loggerFactory
            , LookupsRepository lookupsRepository
            , RodsDbContext db)
        {
            _logger = loggerFactory.CreateLogger<LookupsFunction>();
            _lookupsRepository = lookupsRepository;
            _db = db;
        }


        [Function(nameof(GetACC_INC_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetACC_INC_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ACC_INC_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ACC_INC_TYPE_L>> GetACC_INC_TYPE_L(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetACC_INC_TYPE_L")] HttpRequestData req,
            LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)

        {
            return await _lookupsRepository.GetACC_INC_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetACTIVITY_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetACTIVITY_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ACTIVITY_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ACTIVITY_TYPE_L>> GetACTIVITY_TYPE_L(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetACTIVITY_TYPE_L")] HttpRequestData req,
            LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetACTIVITY_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetADJ_LAND_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetADJ_LAND_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ADJ_LAND_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ADJ_LAND_TYPE_L>> GetADJ_LAND_TYPE_L(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetADJ_LAND_TYPE_L")] HttpRequestData req,
            LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetADJ_LAND_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetAGENCY_NOTIFIED_L))]
        [OpenApiOperation(operationId: nameof(GetAGENCY_NOTIFIED_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<AGENCY_NOTIFIED_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<AGENCY_NOTIFIED_L>> GetAGENCY_NOTIFIED_L(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetAGENCY_NOTIFIED_L")] HttpRequestData req,
            LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetAGENCY_NOTIFIED_L(filter, isThreadEng).ToListAsync();
        }


        [Function(nameof(GetAWD_FEATURE_L))]
        [OpenApiOperation(operationId: nameof(GetAWD_FEATURE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<AWD_FEATURE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<AWD_FEATURE_L>> GetAWD_FEATURE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetAWD_FEATURE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetAWD_FEATURE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetAWD_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetAWD_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<AWD_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<AWD_TYPE_L>> GetAWD_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetAWD_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetAWD_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetBALLAST_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetBALLAST_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<BALLAST_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<BALLAST_TYPE_L>> GetBALLAST_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetBALLAST_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetBALLAST_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetBRAKE_BEAM_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetBRAKE_BEAM_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<BRAKE_BEAM_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<BRAKE_BEAM_TYPE_L>> GetBRAKE_BEAM_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetBRAKE_BEAM_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetBRAKE_BEAM_TYPE_L(filter, isThreadEng).ToListAsync();
        }


        [Function(nameof(GetBRAKE_TEST_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetBRAKE_TEST_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<BRAKE_TEST_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<BRAKE_TEST_TYPE_L>> GetBRAKE_TEST_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetBRAKE_TEST_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetBRAKE_TEST_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetCAR_LOAD_STATUS_L))]
        [OpenApiOperation(operationId: nameof(GetCAR_LOAD_STATUS_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CAR_LOAD_STATUS_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CAR_LOAD_STATUS_L>> GetCAR_LOAD_STATUS_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetCAR_LOAD_STATUS_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetCAR_LOAD_STATUS_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetCAUSE_CODE_L))]
        [OpenApiOperation(operationId: nameof(GetCAUSE_CODE_L))]
        [OpenApiParameter(name: "parentCauseCode", In = ParameterLocation.Query, Required = false, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CAUSE_CODE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CAUSE_CODE_L>> GetCAUSE_CODE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetCAUSE_CODE_L")] HttpRequestData req,
                    int? parentCauseCode)
        {
            return await _lookupsRepository.GetCAUSE_CODE_L(parentCauseCode).ToListAsync();
        }

        [Function(nameof(GetCITY_TOWN_L))]
        [OpenApiOperation(operationId: nameof(GetCITY_TOWN_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CITY_TOWN_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CITY_TOWN_L>> GetCITY_TOWN_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetCITY_TOWN_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly)
        {
            return await _lookupsRepository.GetCITY_TOWN_L(filter).ToListAsync();
        }

        [Function(nameof(GetCLASS_L))]
        [OpenApiOperation(operationId: nameof(GetCLASS_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CLASS_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CLASS_L>> GetCLASS_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetCLASS_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetCLASS_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetCOLLISION_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetCOLLISION_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<COLLISION_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<COLLISION_TYPE_L>> GetCOLLISION_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetCOLLISION_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetCOLLISION_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetCOMPONENT_MANUFACTURER_L))]
        [OpenApiOperation(operationId: nameof(GetCOMPONENT_MANUFACTURER_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<COMPONENT_MANUFACTURER_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<COMPONENT_MANUFACTURER_L>> GetCOMPONENT_MANUFACTURER_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetCOMPONENT_MANUFACTURER_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetCOMPONENT_MANUFACTURER_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetCONSTRUCTION_MATERIAL_L))]
        [OpenApiOperation(operationId: nameof(GetCONSTRUCTION_MATERIAL_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CONSTRUCTION_MATERIAL_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CONSTRUCTION_MATERIAL_L>> GetCONSTRUCTION_MATERIAL_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetCONSTRUCTION_MATERIAL_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetCONSTRUCTION_MATERIAL_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetCOUPLER_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetCOUPLER_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<COUPLER_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<COUPLER_TYPE_L>> GetCOUPLER_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetCOUPLER_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetCOUPLER_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetCREW_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetCREW_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CREW_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CREW_TYPE_L>> GetCREW_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetCREW_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetCREW_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetCURVATURE_DIR_L))]
        [OpenApiOperation(operationId: nameof(GetCURVATURE_DIR_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CURVATURE_DIR_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CURVATURE_DIR_L>> GetCURVATURE_DIR_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetCURVATURE_DIR_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetCURVATURE_DIR_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetCURVATURE_L))]
        [OpenApiOperation(operationId: nameof(GetCURVATURE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CURVATURE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CURVATURE_L>> GetCURVATURE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetCURVATURE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetCURVATURE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetDAMAGE_LEVEL_L))]
        [OpenApiOperation(operationId: nameof(GetDAMAGE_LEVEL_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DAMAGE_LEVEL_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DAMAGE_LEVEL_L>> GetDAMAGE_LEVEL_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDAMAGE_LEVEL_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDAMAGE_LEVEL_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetDAMAGE_LOCATION_L))]
        [OpenApiOperation(operationId: nameof(GetDAMAGE_LOCATION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DAMAGE_LOCATION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DAMAGE_LOCATION_L>> GetDAMAGE_LOCATION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDAMAGE_LOCATION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDAMAGE_LOCATION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetDG_MOVEMENT_AUTHORITY_L))]
        [OpenApiOperation(operationId: nameof(GetDG_MOVEMENT_AUTHORITY_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DG_MOVEMENT_AUTHORITY_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DG_MOVEMENT_AUTHORITY_L>> GetDG_MOVEMENT_AUTHORITY_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDG_MOVEMENT_AUTHORITY_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDG_MOVEMENT_AUTHORITY_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetDG_RELEASE_LOCATION_L))]
        [OpenApiOperation(operationId: nameof(GetDG_RELEASE_LOCATION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DG_RELEASE_LOCATION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DG_RELEASE_LOCATION_L>> GetDG_RELEASE_LOCATION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDG_RELEASE_LOCATION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDG_RELEASE_LOCATION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetDIRECTION_L))]
        [OpenApiOperation(operationId: nameof(GetDIRECTION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DIRECTION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DIRECTION_L>> GetDIRECTION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDIRECTION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDIRECTION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetDISCOVERED_BY_L))]
        [OpenApiOperation(operationId: nameof(GetDISCOVERED_BY_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DISCOVERED_BY_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DISCOVERED_BY_L>> GetDISCOVERED_BY_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDISCOVERED_BY_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDISCOVERED_BY_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetDITCHLIGHT_L))]
        [OpenApiOperation(operationId: nameof(GetDITCHLIGHT_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DITCHLIGHT_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DITCHLIGHT_L>> GetDITCHLIGHT_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDITCHLIGHT_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDITCHLIGHT_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetDRAFT_GEAR_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetDRAFT_GEAR_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DRAFT_GEAR_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DRAFT_GEAR_TYPE_L>> GetDRAFT_GEAR_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDRAFT_GEAR_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDRAFT_GEAR_TYPE_L(filter, isThreadEng).ToListAsync();
        }


        [Function(nameof(GetDRAFT_LOCATION_L))]
        [OpenApiOperation(operationId: nameof(GetDRAFT_LOCATION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DRAFT_LOCATION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DRAFT_LOCATION_L>> GetDRAFT_LOCATION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDRAFT_LOCATION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDRAFT_LOCATION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetDRIVER_ACTION_L))]
        [OpenApiOperation(operationId: nameof(GetDRIVER_ACTION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DRIVER_ACTION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DRIVER_ACTION_L>> GetDRIVER_ACTION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDRIVER_ACTION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDRIVER_ACTION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetDRIVER_VISIBILITY_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetDRIVER_VISIBILITY_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DRIVER_VISIBILITY_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DRIVER_VISIBILITY_TYPE_L>> GetDRIVER_VISIBILITY_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDRIVER_VISIBILITY_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDRIVER_VISIBILITY_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetDUTY_CALL_L))]
        [OpenApiOperation(operationId: nameof(GetDUTY_CALL_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DUTY_CALL_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DUTY_CALL_L>> GetDUTY_CALL_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetDUTY_CALL_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetDUTY_CALL_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetEASE_OF_EGRESS_L))]
        [OpenApiOperation(operationId: nameof(GetEASE_OF_EGRESS_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EASE_OF_EGRESS_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<EASE_OF_EGRESS_L>> GetEASE_OF_EGRESS_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetEASE_OF_EGRESS_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetEASE_OF_EGRESS_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetEGRESS_DIFFICULT_L))]
        [OpenApiOperation(operationId: nameof(GetEGRESS_DIFFICULT_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EGRESS_DIFFICULT_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<EGRESS_DIFFICULT_L>> GetEGRESS_DIFFICULT_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetEGRESS_DIFFICULT_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetEGRESS_DIFFICULT_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetEGRESS_ROUTE_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetEGRESS_ROUTE_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EGRESS_ROUTE_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<EGRESS_ROUTE_TYPE_L>> GetEGRESS_ROUTE_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetEGRESS_ROUTE_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetEGRESS_ROUTE_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetEMERGENCY_EQUIPMENT_L))]
        [OpenApiOperation(operationId: nameof(GetEMERGENCY_EQUIPMENT_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EMERGENCY_EQUIPMENT_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<EMERGENCY_EQUIPMENT_L>> GetEMERGENCY_EQUIPMENT_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetEMERGENCY_EQUIPMENT_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetEMERGENCY_EQUIPMENT_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetEVAC_AGENCY_L))]
        [OpenApiOperation(operationId: nameof(GetEVAC_AGENCY_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EVAC_AGENCY_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<EVAC_AGENCY_L>> GetEVAC_AGENCY_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetEVAC_AGENCY_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetEVAC_AGENCY_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetENTRY_POINT_L))]
        [OpenApiOperation(operationId: nameof(GetENTRY_POINT_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ENTRY_POINT_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ENTRY_POINT_L>> GetENTRY_POINT_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetENTRY_POINT_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetENTRY_POINT_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetFENCE_CONDITION_L))]
        [OpenApiOperation(operationId: nameof(GetFENCE_CONDITION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<FENCE_CONDITION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<FENCE_CONDITION_L>> GetFENCE_CONDITION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetFENCE_CONDITION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetFENCE_CONDITION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetFROG_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetFROG_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<FROG_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<FROG_TYPE_L>> GetFROG_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetFROG_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetFROG_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetFUEL_LOST_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetFUEL_LOST_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<FUEL_LOST_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<FUEL_LOST_TYPE_L>> GetFUEL_LOST_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetFUEL_LOST_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetFUEL_LOST_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetGENDER_L))]
        [OpenApiOperation(operationId: nameof(GetGENDER_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<GENDER_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<GENDER_L>> GetGENDER_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetGENDER_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetGENDER_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetGROUND_CONDITION_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetGROUND_CONDITION_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<GROUND_CONDITION_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<GROUND_CONDITION_TYPE_L>> GetGROUND_CONDITION_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetGROUND_CONDITION_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetGROUND_CONDITION_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetHANDBRAKE_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetHANDBRAKE_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<HANDBRAKE_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<HANDBRAKE_TYPE_L>> GetHANDBRAKE_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetHANDBRAKE_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetHANDBRAKE_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetHEADLIGHT_L))]
        [OpenApiOperation(operationId: nameof(GetHEADLIGHT_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<HEADLIGHT_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<HEADLIGHT_L>> GetHEADLIGHT_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetHEADLIGHT_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetHEADLIGHT_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetHWY_SIGN_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetHWY_SIGN_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<HWY_SIGN_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<HWY_SIGN_TYPE_L>> GetHWY_SIGN_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetHWY_SIGN_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetHWY_SIGN_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetINDIVIDUAL_ROLE_L))]
        [OpenApiOperation(operationId: nameof(GetINDIVIDUAL_ROLE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<INDIVIDUAL_ROLE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<INDIVIDUAL_ROLE_L>> GetINDIVIDUAL_ROLE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetINDIVIDUAL_ROLE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetINDIVIDUAL_ROLE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetJOURNAL_SIZE_L))]
        [OpenApiOperation(operationId: nameof(GetJOURNAL_SIZE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<JOURNAL_SIZE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<JOURNAL_SIZE_L>> GetJOURNAL_SIZE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetJOURNAL_SIZE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetJOURNAL_SIZE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetLAB_NAME_L))]
        [OpenApiOperation(operationId: nameof(GetLAB_NAME_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<LAB_NAME_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<LAB_NAME_L>> GetLAB_NAME_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetLAB_NAME_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetLAB_NAME_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetLANGUAGE_L))]
        [OpenApiOperation(operationId: nameof(GetLANGUAGE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<LANGUAGE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<LANGUAGE_L>> GetLANGUAGE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetLANGUAGE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetLANGUAGE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetLIGHT_CONDITION_L))]
        [OpenApiOperation(operationId: nameof(GetLIGHT_CONDITION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<LIGHT_CONDITION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<LIGHT_CONDITION_L>> GetLIGHT_CONDITION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetLIGHT_CONDITION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetLIGHT_CONDITION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetLOCATION_L))]
        [OpenApiOperation(operationId: nameof(GetLOCATION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<LOCATION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<LOCATION_L>> GetLOCATION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetLOCATION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetLOCATION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetMAIN_TRACK_AUTHORIZATION_L))]
        [OpenApiOperation(operationId: nameof(GetMAIN_TRACK_AUTHORIZATION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<MAIN_TRACK_AUTHORIZATION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<MAIN_TRACK_AUTHORIZATION_L>> GetMAIN_TRACK_AUTHORIZATION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetMAIN_TRACK_AUTHORIZATION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetMAIN_TRACK_AUTHORIZATION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetMEDICAL_CONDITION_L))]
        [OpenApiOperation(operationId: nameof(GetMEDICAL_CONDITION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<MEDICAL_CONDITION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<MEDICAL_CONDITION_L>> GetMEDICAL_CONDITION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetMEDICAL_CONDITION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetMEDICAL_CONDITION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetMETALLURGY_L))]
        [OpenApiOperation(operationId: nameof(GetMETALLURGY_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<METALLURGY_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<METALLURGY_L>> GetMETALLURGY_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetMETALLURGY_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetMETALLURGY_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetMOTIVE_POWER_CONTROL_L))]
        [OpenApiOperation(operationId: nameof(GetMOTIVE_POWER_CONTROL_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<MOTIVE_POWER_CONTROL_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<MOTIVE_POWER_CONTROL_L>> GetMOTIVE_POWER_CONTROL_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetMOTIVE_POWER_CONTROL_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetMOTIVE_POWER_CONTROL_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetMOVEMENT_CONTROL_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetMOVEMENT_CONTROL_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<MOVEMENT_CONTROL_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<MOVEMENT_CONTROL_TYPE_L>> GetMOVEMENT_CONTROL_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetMOVEMENT_CONTROL_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetMOVEMENT_CONTROL_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetNON_DG_CARGO_L))]
        [OpenApiOperation(operationId: nameof(GetNON_DG_CARGO_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<NON_DG_CARGO_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<NON_DG_CARGO_L>> GetNON_DG_CARGO_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetNON_DG_CARGO_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetNON_DG_CARGO_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetOCC_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetOCC_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<OCC_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<OCC_TYPE_L>> GetOCC_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetOCC_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetOCC_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetOTHER_REPORTS_RECEIVED_L))]
        [OpenApiOperation(operationId: nameof(GetOTHER_REPORTS_RECEIVED_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<OTHER_REPORTS_RECEIVED_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<OTHER_REPORTS_RECEIVED_L>> GetOTHER_REPORTS_RECEIVED_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetOTHER_REPORTS_RECEIVED_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetOTHER_REPORTS_RECEIVED_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetPART_NAME_L))]
        [OpenApiOperation(operationId: nameof(GetPART_NAME_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<PART_NAME_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<PART_NAME_L>> GetPART_NAME_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetPART_NAME_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetPART_NAME_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetPRECIPITATION_INTENSITY_L))]
        [OpenApiOperation(operationId: nameof(GetPRECIPITATION_INTENSITY_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<PRECIPITATION_INTENSITY_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<PRECIPITATION_INTENSITY_L>> GetPRECIPITATION_INTENSITY_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetPRECIPITATION_INTENSITY_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetPRECIPITATION_INTENSITY_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetPRECIPITATION_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetPRECIPITATION_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<PRECIPITATION_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<PRECIPITATION_TYPE_L>> GetPRECIPITATION_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetPRECIPITATION_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetPRECIPITATION_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetPRODUCT_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetPRODUCT_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<PRODUCT_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<PRODUCT_TYPE_L>> GetPRODUCT_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetPRODUCT_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetPRODUCT_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetPROPERTY_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetPROPERTY_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<PROPERTY_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<PROPERTY_TYPE_L>> GetPROPERTY_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetPROPERTY_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetPROPERTY_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetPROVINCE_L))]
        [OpenApiOperation(operationId: nameof(GetPROVINCE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<PROVINCE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<PROVINCE_L>> GetPROVINCE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetPROVINCE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetPROVINCE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetRAIL_INSTALLED_L))]
        [OpenApiOperation(operationId: nameof(GetRAIL_INSTALLED_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RAIL_INSTALLED_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<RAIL_INSTALLED_L>> GetRAIL_INSTALLED_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetRAIL_INSTALLED_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetRAIL_INSTALLED_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetRAIL_MANUFACTURER_L))]
        [OpenApiOperation(operationId: nameof(GetRAIL_MANUFACTURER_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RAIL_MANUFACTURER_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<RAIL_MANUFACTURER_L>> GetRAIL_MANUFACTURER_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetRAIL_MANUFACTURER_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetRAIL_MANUFACTURER_L(filter, isThreadEng).ToListAsync();
        }


        [Function(nameof(GetRAIL_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetRAIL_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RAIL_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<RAIL_TYPE_L>> GetRAIL_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetRAIL_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetRAIL_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetREGION_L))]
        [OpenApiOperation(operationId: nameof(GetREGION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<REGION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<REGION_L>> GetREGION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetREGION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetREGION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetRELEASE_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetRELEASE_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RELEASE_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<RELEASE_TYPE_L>> GetRELEASE_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetRELEASE_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetRELEASE_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetREPORTING_CO_L))]
        [OpenApiOperation(operationId: nameof(GetREPORTING_CO_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<REPORTING_CO_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<REPORTING_CO_L>> GetREPORTING_CO_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetREPORTING_CO_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetREPORTING_CO_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetREPORTED_BY_L))]
        [OpenApiOperation(operationId: nameof(GetREPORTED_BY_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<REPORTED_BY_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<REPORTED_BY_L>> GetREPORTED_BY_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetREPORTED_BY_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetREPORTED_BY_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetROAD_CONDITION_L))]
        [OpenApiOperation(operationId: nameof(GetROAD_CONDITION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ROAD_CONDITION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ROAD_CONDITION_L>> GetROAD_CONDITION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetROAD_CONDITION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetROAD_CONDITION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetRS_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetRS_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RS_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<RS_TYPE_L>> GetRS_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetRS_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetRS_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSBU_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetSBU_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SBU_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SBU_TYPE_L>> GetSBU_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSBU_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSBU_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSHIPPING_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetSHIPPING_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SHIPPING_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SHIPPING_TYPE_L>> GetSHIPPING_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSHIPPING_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSHIPPING_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSIGN_CONDITION_L))]
        [OpenApiOperation(operationId: nameof(GetSIGN_CONDITION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SIGN_CONDITION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SIGN_CONDITION_L>> GetSIGN_CONDITION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSIGN_CONDITION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSIGN_CONDITION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSIGNAL_APPLICATION_L))]
        [OpenApiOperation(operationId: nameof(GetSIGNAL_APPLICATION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SIGNAL_APPLICATION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SIGNAL_APPLICATION_L>> GetSIGNAL_APPLICATION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSIGNAL_APPLICATION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSIGNAL_APPLICATION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSIGNAL_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetSIGNAL_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SIGNAL_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SIGNAL_TYPE_L>> GetSIGNAL_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSIGNAL_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSIGNAL_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSILL_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetSILL_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SILL_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SILL_TYPE_L>> GetSILL_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSILL_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSILL_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSKY_CONDITION_L))]
        [OpenApiOperation(operationId: nameof(GetSKY_CONDITION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SKY_CONDITION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SKY_CONDITION_L>> GetSKY_CONDITION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSKY_CONDITION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSKY_CONDITION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSTATION_L))]
        [OpenApiOperation(operationId: nameof(GetSTATION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<STATION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<STATION_L>> GetSTATION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSTATION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSTATION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSTATION_LAST_CERT_CAR_L))]
        [OpenApiOperation(operationId: nameof(GetSTATION_LAST_CERT_CAR_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<STATION_LAST_CERT_CAR_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<STATION_LAST_CERT_CAR_L>> GetSTATION_LAST_CERT_CAR_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSTATION_LAST_CERT_CAR_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSTATION_LAST_CERT_CAR_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSTATS_CATEGORY_L))]
        [OpenApiOperation(operationId: nameof(GetSTATS_CATEGORY_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<STATS_CATEGORY_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<STATS_CATEGORY_L>> GetSTATS_CATEGORY_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSTATS_CATEGORY_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSTATS_CATEGORY_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSTRUCTURE_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetSTRUCTURE_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<STRUCTURE_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<STRUCTURE_TYPE_L>> GetSTRUCTURE_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSTRUCTURE_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSTRUCTURE_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSUBD_NAME_L))]
        [OpenApiOperation(operationId: nameof(GetSUBD_NAME_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SUBD_NAME_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SUBD_NAME_L>> GetSUBD_NAME_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSUBD_NAME_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSUBD_NAME_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSUBD_OWNER_L))]
        [OpenApiOperation(operationId: nameof(GetSUBD_OWNER_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SUBD_OWNER_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SUBD_OWNER_L>> GetSUBD_OWNER_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSUBD_OWNER_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSUBD_OWNER_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSUBGRADE_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetSUBGRADE_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SUBGRADE_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SUBGRADE_TYPE_L>> GetSUBGRADE_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSUBGRADE_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSUBGRADE_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSWITCH_DIR_L))]
        [OpenApiOperation(operationId: nameof(GetSWITCH_DIR_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SWITCH_DIR_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SWITCH_DIR_L>> GetSWITCH_DIR_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSWITCH_DIR_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSWITCH_DIR_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetSWITCH_POSITION_L))]
        [OpenApiOperation(operationId: nameof(GetSWITCH_POSITION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SWITCH_POSITION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SWITCH_POSITION_L>> GetSWITCH_POSITION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetSWITCH_POSITION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetSWITCH_POSITION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTANK_SPEC_INIT_L))]
        [OpenApiOperation(operationId: nameof(GetTANK_SPEC_INIT_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TANK_SPEC_INIT_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TANK_SPEC_INIT_L>> GetTANK_SPEC_INIT_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTANK_SPEC_INIT_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTANK_SPEC_INIT_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTANK_SPEC_L))]
        [OpenApiOperation(operationId: nameof(GetTANK_SPEC_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TANK_SPEC_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TANK_SPEC_L>> GetTANK_SPEC_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTANK_SPEC_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTANK_SPEC_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTIBS_L))]
        [OpenApiOperation(operationId: nameof(GetTIBS_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TIBS_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TIBS_L>> GetTIBS_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTIBS_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTIBS_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTIE_MATERIAL_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetTIE_MATERIAL_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TIE_MATERIAL_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TIE_MATERIAL_TYPE_L>> GetTIE_MATERIAL_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTIE_MATERIAL_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTIE_MATERIAL_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTIMEZONE_L))]
        [OpenApiOperation(operationId: nameof(GetTIMEZONE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TIMEZONE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TIMEZONE_L>> GetTIMEZONE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTIMEZONE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTIMEZONE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTIE_PLATE_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetTIE_PLATE_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TIE_PLATE_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TIE_PLATE_TYPE_L>> GetTIE_PLATE_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTIE_PLATE_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTIE_PLATE_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTOPOGRAPHY_L))]
        [OpenApiOperation(operationId: nameof(GetTOPOGRAPHY_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TOPOGRAPHY_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TOPOGRAPHY_L>> GetTOPOGRAPHY_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTOPOGRAPHY_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTOPOGRAPHY_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTRACK_FASTENER_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetTRACK_FASTENER_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TRACK_FASTENER_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TRACK_FASTENER_TYPE_L>> GetTRACK_FASTENER_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTRACK_FASTENER_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTRACK_FASTENER_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTRACK_GRADIENT_L))]
        [OpenApiOperation(operationId: nameof(GetTRACK_GRADIENT_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TRACK_GRADIENT_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TRACK_GRADIENT_L>> GetTRACK_GRADIENT_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTRACK_GRADIENT_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTRACK_GRADIENT_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTRACK_INSPECT_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetTRACK_INSPECT_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TRACK_INSPECT_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TRACK_INSPECT_TYPE_L>> GetTRACK_INSPECT_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTRACK_INSPECT_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTRACK_INSPECT_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTRACK_OWNER_L))]
        [OpenApiOperation(operationId: nameof(GetTRACK_OWNER_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TRACK_OWNER_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TRACK_OWNER_L>> GetTRACK_OWNER_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTRACK_OWNER_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTRACK_OWNER_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTRACK_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetTRACK_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TRACK_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TRACK_TYPE_L>> GetTRACK_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTRACK_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTRACK_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTRAIN_CONTROL_L))]
        [OpenApiOperation(operationId: nameof(GetTRAIN_CONTROL_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TRAIN_CONTROL_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TRAIN_CONTROL_L>> GetTRAIN_CONTROL_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTRAIN_CONTROL_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTRAIN_CONTROL_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTRAIN_OPERATOR_L))]
        [OpenApiOperation(operationId: nameof(GetTRAIN_OPERATOR_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TRAIN_OPERATOR_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TRAIN_OPERATOR_L>> GetTRAIN_OPERATOR_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTRAIN_OPERATOR_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTRAIN_OPERATOR_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTRAIN_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetTRAIN_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TRAIN_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TRAIN_TYPE_L>> GetTRAIN_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTRAIN_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTRAIN_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTRAIN_VISIBILITY_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetTRAIN_VISIBILITY_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TRAIN_VISIBILITY_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TRAIN_VISIBILITY_TYPE_L>> GetTRAIN_VISIBILITY_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTRAIN_VISIBILITY_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTRAIN_VISIBILITY_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTURNOUT_DIR_L))]
        [OpenApiOperation(operationId: nameof(GetTURNOUT_DIR_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TURNOUT_DIR_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TURNOUT_DIR_L>> GetTURNOUT_DIR_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTURNOUT_DIR_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTURNOUT_DIR_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetTURNOUT_SWITCH_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetTURNOUT_SWITCH_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TURNOUT_SWITCH_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TURNOUT_SWITCH_TYPE_L>> GetTURNOUT_SWITCH_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetTURNOUT_SWITCH_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetTURNOUT_SWITCH_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetVEHICLE_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetVEHICLE_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<VEHICLE_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<VEHICLE_TYPE_L>> GetVEHICLE_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetVEHICLE_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetVEHICLE_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetWAYSIDE_INSTALL_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetWAYSIDE_INSTALL_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WAYSIDE_INSTALL_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WAYSIDE_INSTALL_TYPE_L>> GetWAYSIDE_INSTALL_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetWAYSIDE_INSTALL_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetWAYSIDE_INSTALL_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetWEATHER_SOURCE_L))]
        [OpenApiOperation(operationId: nameof(GetWEATHER_SOURCE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WEATHER_SOURCE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WEATHER_SOURCE_L>> GetWEATHER_SOURCE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetWEATHER_SOURCE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetWEATHER_SOURCE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetWHEEL_CLASS_L))]
        [OpenApiOperation(operationId: nameof(GetWHEEL_CLASS_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WHEEL_CLASS_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WHEEL_CLASS_L>> GetWHEEL_CLASS_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetWHEEL_CLASS_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetWHEEL_CLASS_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetWHEEL_DIAMETER_L))]
        [OpenApiOperation(operationId: nameof(GetWHEEL_DIAMETER_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WHEEL_DIAMETER_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WHEEL_DIAMETER_L>> GetWHEEL_DIAMETER_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetWHEEL_DIAMETER_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetWHEEL_DIAMETER_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetWHEEL_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetWHEEL_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WHEEL_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WHEEL_TYPE_L>> GetWHEEL_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetWHEEL_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetWHEEL_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetWIND_L))]
        [OpenApiOperation(operationId: nameof(GetWIND_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WIND_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WIND_L>> GetWIND_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetWIND_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetWIND_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetXING_IMPACT_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetXING_IMPACT_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<XING_IMPACT_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<XING_IMPACT_TYPE_L>> GetXING_IMPACT_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetXING_IMPACT_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetXING_IMPACT_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetXING_LOCATION_L))]
        [OpenApiOperation(operationId: nameof(GetXING_LOCATION_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<XING_LOCATION_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<XING_LOCATION_L>> GetXING_LOCATION_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetXING_LOCATION_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetXING_LOCATION_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetXING_ROAD_APPROACH_L))]
        [OpenApiOperation(operationId: nameof(GetXING_ROAD_APPROACH_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<XING_ROAD_APPROACH_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<XING_ROAD_APPROACH_L>> GetXING_ROAD_APPROACH_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetXING_ROAD_APPROACH_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetXING_ROAD_APPROACH_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetYARD_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetYARD_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<YARD_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<YARD_TYPE_L>> GetYARD_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetYARD_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetYARD_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetXING_SIGHTLINE_L))]
        [OpenApiOperation(operationId: nameof(GetXING_SIGHTLINE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<XING_SIGHTLINE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<XING_SIGHTLINE_L>> GetXING_SIGHTLINE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetXING_SIGHTLINE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetXING_SIGHTLINE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetXING_TYPE_L))]
        [OpenApiOperation(operationId: nameof(GetXING_TYPE_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<XING_TYPE_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<XING_TYPE_L>> GetXING_TYPE_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetXING_TYPE_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetXING_TYPE_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetYARD_NAME_L))]
        [OpenApiOperation(operationId: nameof(GetYARD_NAME_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<YARD_NAME_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<YARD_NAME_L>> GetYARD_NAME_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetYARD_NAME_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetYARD_NAME_L(filter, isThreadEng).ToListAsync();
        }

        [Function(nameof(GetYARD_OWNER_L))]
        [OpenApiOperation(operationId: nameof(GetYARD_OWNER_L))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "isThreadEng", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<YARD_OWNER_VM>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<YARD_OWNER_L>> GetYARD_OWNER_L(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/GetYARD_OWNER_L")] HttpRequestData req,
                    LookupStatusFilter filter = LookupStatusFilter.ActiveOnly, bool isThreadEng = true)
        {
            return await _lookupsRepository.GetYARD_OWNER_L(filter, isThreadEng).ToListAsync();
        }

    }
}

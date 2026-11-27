using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Net;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using LookupsRepository = TSB.RODS.Data.Repositories.LookupsRepository;
using static TSB.RODS.Data.Enumerations.Enums;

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


        [Function(nameof(GetAccIncType))]
        [OpenApiOperation(operationId: nameof(GetAccIncType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<AccIncTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<AccIncTypeVm>> GetAccIncType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/accIncType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetAccIncTypeAsync(lang, filter);
        }

        [Function(nameof(GetActivityType))]
        [OpenApiOperation(operationId: nameof(GetActivityType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ActivityTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ActivityTypeVm>> GetActivityType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/activityType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetActivityTypeAsync(lang, filter);
        }


        [Function(nameof(GetAdjLandType))]
        [OpenApiOperation(operationId: nameof(GetAdjLandType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<AdjLandTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<AdjLandTypeVm>> GetAdjLandType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/adjLandType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetAdjLandTypeAsync(lang, filter);
        }


        [Function(nameof(GetAgencyNotified))]
        [OpenApiOperation(operationId: nameof(GetAgencyNotified), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<AgencyNotifiedVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<AgencyNotifiedVm>> GetAgencyNotified(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/agencyNotified")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetAgencyNotifiedAsync(lang, filter);
        }


        [Function(nameof(GetAwdFeature))]
        [OpenApiOperation(operationId: nameof(GetAwdFeature), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<AwdFeatureVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<AwdFeatureVm>> GetAwdFeature([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/awdFeature")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetAwdFeatureAsync(lang, filter);
        }


        [Function(nameof(GetAwdType))]
        [OpenApiOperation(operationId: nameof(GetAwdType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<AwdTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<AwdTypeVm>> GetAwdType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/awdType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetAwdTypeAsync(lang, filter);
        }

        [Function(nameof(GetBallastType))]
        [OpenApiOperation(operationId: nameof(GetBallastType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<BallastTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<BallastTypeVm>> GetBallastType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/ballastType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetBallastTypeAsync(lang, filter);
        }


        [Function(nameof(GetBrakeBeamType))]
        [OpenApiOperation(operationId: nameof(GetBrakeBeamType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<BrakeBeamTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<BrakeBeamTypeVm>> GetBrakeBeamType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/brakeBeamType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetBrakeBeamTypeAsync(lang, filter);
        }

        [Function(nameof(GetBrakeTestType))]
        [OpenApiOperation(operationId: nameof(GetBrakeTestType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<BrakeTestTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<BrakeTestTypeVm>> GetBrakeTestType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/brakeTestType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetBrakeTestTypeAsync(lang, filter);
        }

        [Function(nameof(GetCarLoadStatus))]
        [OpenApiOperation(operationId: nameof(GetCarLoadStatus), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CarLoadStatusVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CarLoadStatusVm>> GetCarLoadStatus([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/carLoadStatus")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetCarLoadStatusAsync(lang, filter);
        }


        [Function(nameof(GetCauseCodes))]
        [OpenApiOperation(operationId: nameof(GetCauseCodes), tags: ["Lookups"])]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CauseCodeVm>))]
        public async Task<IEnumerable<CauseCodeVm>> GetCauseCodes(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/causeCode")] HttpRequestData req,
            CancellationToken cancellationToken) =>
            await _lookupsRepository.GetCauseCodeByParentAsync(null, cancellationToken);

        [Function(nameof(GetCauseCodeByParent))]
        [OpenApiOperation(operationId: nameof(GetCauseCodeByParent), tags: ["Lookups"])]
        [OpenApiParameter(name: "parentCauseCode", In = ParameterLocation.Path, Required = false, Type = typeof(int?))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CauseCodeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CauseCodeVm>> GetCauseCodeByParent(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/causeCode/parentCauseCode")] HttpRequestData req,
                    int? parentCauseCode)
        {
            return await _lookupsRepository.GetCauseCodeByParentAsync(parentCauseCode);
        }

        [Function(nameof(GetCityTown))]
        [OpenApiOperation(operationId: nameof(GetCityTown), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CityTownVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CityTownVm>> GetCityTown([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/cityTown")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetCityTownAsync(lang, filter);
        }

        [Function(nameof(GetClass))]
        [OpenApiOperation(operationId: nameof(GetClass), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ClassVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ClassVm>> GetClass([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/class")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetClassAsync(lang, filter);
        }

        [Function(nameof(GetCollisionType))]
        [OpenApiOperation(operationId: nameof(GetCollisionType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CollisionTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CollisionTypeVm>> GetCollisionType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/collisionType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetCollisionTypeAsync(lang, filter);
        }

        [Function(nameof(GetComponentManufacturer))]
        [OpenApiOperation(operationId: nameof(GetComponentManufacturer), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ComponentManufacturerVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ComponentManufacturerVm>> GetComponentManufacturer([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/componentManufacturer")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetComponentManufacturerAsync(lang, filter);
        }

        [Function(nameof(GetConstructionMaterial))]
        [OpenApiOperation(operationId: nameof(GetConstructionMaterial), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ConstructionMaterialVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ConstructionMaterialVm>> GetConstructionMaterial([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/constructionMaterial")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetConstructionMaterialAsync(lang, filter);
        }


        [Function(nameof(GetCouplerType))]
        [OpenApiOperation(operationId: nameof(GetCouplerType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CouplerTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CouplerTypeVm>> GetCouplerType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/couplerType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetCouplerTypeAsync(lang, filter);
        }

        [Function(nameof(GetCrewType))]
        [OpenApiOperation(operationId: nameof(GetCrewType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CrewTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CrewTypeVm>> GetCrewType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/crewType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetCrewTypeAsync(lang, filter);
        }

        [Function(nameof(GetCurvatureDir))]
        [OpenApiOperation(operationId: nameof(GetCurvatureDir), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CurvatureDirVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CurvatureDirVm>> GetCurvatureDir([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/curvatureDir")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetCurvatureDirAsync(lang, filter);
        }


        [Function(nameof(GetCurvature))]
        [OpenApiOperation(operationId: nameof(GetCurvature), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<CurvatureVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<CurvatureVm>> GetCurvature([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/curvature")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetCurvatureAsync(lang, filter);
        }

        [Function(nameof(GetDamageLevel))]
        [OpenApiOperation(operationId: nameof(GetDamageLevel), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DamageLevelVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DamageLevelVm>> GetDamageLevel([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/damageLevel")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetDamageLevelAsync(lang, filter);
        }

        [Function(nameof(GetDamageLocation))]
        [OpenApiOperation(operationId: nameof(GetDamageLocation), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DamageLocationVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DamageLocationVm>> GetDamageLocation([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/damageLocation")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetDamageLocationAsync(lang, filter);
        }


        [Function(nameof(GetDgMovementAuthority))]
        [OpenApiOperation(operationId: nameof(GetDgMovementAuthority), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DgMovementAuthorityVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DgMovementAuthorityVm>> GetDgMovementAuthority([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/dgMovementAuthority")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetDgMovementAuthorityAsync(lang, filter);
        }

        [Function(nameof(GetDgReleaseLocation))]
        [OpenApiOperation(operationId: nameof(GetDgReleaseLocation), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DgReleaseLocationVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DgReleaseLocationVm>> GetDgReleaseLocation([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/dgReleaseLocation")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetDgReleaseLocationAsync(lang, filter);
        }

        [Function(nameof(GetDirection))]
        [OpenApiOperation(operationId: nameof(GetDirection), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DirectionVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DirectionVm>> GetDirection([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/direction")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetDirectionAsync(lang, filter);
        }


        [Function(nameof(GetDiscoveredBy))]
        [OpenApiOperation(operationId: nameof(GetDiscoveredBy), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DiscoveredByVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DiscoveredByVm>> GetDiscoveredBy(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/discoveredBy")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetDiscoveredByAsync(lang, filter);
        }

        [Function(nameof(GetDitchlight))]
        [OpenApiOperation(operationId: nameof(GetDitchlight), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DitchlightVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DitchlightVm>> GetDitchlight(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/ditchlight")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetDitchlightAsync(lang, filter);
        }

        [Function(nameof(GetDraftGearType))]
        [OpenApiOperation(operationId: nameof(GetDraftGearType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DraftGearTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DraftGearTypeVm>> GetDraftGearType(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/draftGearType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetDraftGearTypeAsync(lang, filter);
        }

        [Function(nameof(GetDraftLocation))]
        [OpenApiOperation(operationId: nameof(GetDraftLocation), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DraftLocationVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DraftLocationVm>> GetDraftLocation(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/draftLocation")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetDraftLocationAsync(lang, filter);
        }

        [Function(nameof(GetDriverAction))]
        [OpenApiOperation(operationId: nameof(GetDriverAction), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DriverActionVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DriverActionVm>> GetDriverAction(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/driverAction")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetDriverActionAsync(lang, filter);
        }


        [Function(nameof(GetDriverVisibilityType))]
        [OpenApiOperation(operationId: nameof(GetDriverVisibilityType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DriverVisibilityTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DriverVisibilityTypeVm>> GetDriverVisibilityType(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/driverVisibilityType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetDriverVisibilityTypeAsync(lang, filter);
        }

        [Function(nameof(GetDutyCall))]
        [OpenApiOperation(operationId: nameof(GetDutyCall), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<DutyCallVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<DutyCallVm>> GetDutyCall(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/dutyCall")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetDutyCallAsync(lang, filter);
        }

        [Function(nameof(GetEaseOfEgress))]
        [OpenApiOperation(operationId: nameof(GetEaseOfEgress), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EaseOfEgressVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<EaseOfEgressVm>> GetEaseOfEgress(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/easeOfEgress")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetEaseOfEgressAsync(lang, filter);
        }


        [Function(nameof(GetEgressDifficult))]
        [OpenApiOperation(operationId: nameof(GetEgressDifficult), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EgressDifficultVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<EgressDifficultVm>> GetEgressDifficult(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/egressDifficult")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetEgressDifficultAsync(lang, filter);
        }

        [Function(nameof(GetEgressRouteType))]
        [OpenApiOperation(operationId: nameof(GetEgressRouteType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EgressRouteTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<EgressRouteTypeVm>> GetEgressRouteType(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/egressRouteType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetEgressRouteTypeAsync(lang, filter);
        }

        [Function(nameof(GetEmergencyEquipment))]
        [OpenApiOperation(operationId: nameof(GetEmergencyEquipment), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EmergencyEquipmentVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<EmergencyEquipmentVm>> GetEmergencyEquipment(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/emergencyEquipment")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetEmergencyEquipmentAsync(lang, filter);
        }

        [Function(nameof(GetEvacAgency))]
        [OpenApiOperation(operationId: nameof(GetEvacAgency), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EvacAgencyVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<EvacAgencyVm>> GetEvacAgency(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/evacAgency")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetEvacAgencyAsync(lang, filter);
        }


        [Function(nameof(GetEntryPoint))]
        [OpenApiOperation(operationId: nameof(GetEntryPoint), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EntryPointVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<EntryPointVm>> GetEntryPoint(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/entrypoint")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetEntryPointAsync(lang, filter);
        }

        [Function(nameof(GetFenceCondition))]
        [OpenApiOperation(operationId: nameof(GetFenceCondition), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<FenceConditionVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<FenceConditionVm>> GetFenceCondition(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/fencecondition")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetFenceConditionAsync(lang, filter);
        }

        [Function(nameof(GetFrogType))]
        [OpenApiOperation(operationId: nameof(GetFrogType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<FrogTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<FrogTypeVm>> GetFrogType(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/frogtype")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetFrogTypeAsync(lang, filter);
        }

        [Function(nameof(GetFuelLostType))]
        [OpenApiOperation(operationId: nameof(GetFuelLostType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<FuelLostTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<FuelLostTypeVm>> GetFuelLostType(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/fulllosttype")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetFuelLostTypeAsync(lang, filter);
        }


        [Function(nameof(GetGender))]
        [OpenApiOperation(operationId: nameof(GetGender), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<GenderVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<GenderVm>> GetGender(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/gender")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetGenderAsync(lang, filter);
        }

        [Function(nameof(GetGroundConditionType))]
        [OpenApiOperation(operationId: nameof(GetGroundConditionType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<GroundConditionTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<GroundConditionTypeVm>> GetGroundConditionType(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/groundconditiontype")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetGroundConditionTypeAsync(lang, filter);
        }

        [Function(nameof(GetHandbrakeType))]
        [OpenApiOperation(operationId: nameof(GetHandbrakeType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<HandbrakeTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<HandbrakeTypeVm>> GetHandbrakeType(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/handbraketype")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetHandbrakeTypeAsync(lang, filter);
        }

        [Function(nameof(GetHeadlight))]
        [OpenApiOperation(operationId: nameof(GetHeadlight), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<HeadlightVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<List<HeadlightVm>> GetHeadlight(
                    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/headlight")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetHeadlightAsync(lang, filter);
        }


        [Function(nameof(GetHwySignType))]
        [OpenApiOperation(operationId: nameof(GetHwySignType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<HwySignTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<HwySignTypeVm>> GetHwySignType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/HwySignType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetHwySignTypeAsync(lang, filter);
        }

        [Function(nameof(GetIndividualRole))]
        [OpenApiOperation(operationId: nameof(GetIndividualRole), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<IndividualRoleVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<IndividualRoleVm>> GetIndividualRole([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/IndividualRole")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetIndividualRoleAsync(lang, filter);
        }

        [Function(nameof(GetJournalSize))]
        [OpenApiOperation(operationId: nameof(GetJournalSize), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<JournalSizeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<JournalSizeVm>> GetJournalSize([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/JournalSize")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetJournalSizeAsync(lang, filter);
        }

        [Function(nameof(GetLabName))]
        [OpenApiOperation(operationId: nameof(GetLabName), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<LabNameVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<LabNameVm>> GetLabName([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/LabName")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetLabNameAsync(lang, filter);
        }


        [Function(nameof(GetLanguage))]
        [OpenApiOperation(operationId: nameof(GetLanguage), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<LanguageVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<LanguageVm>> GetLanguage([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/Language")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetLanguageAsync(lang, filter);
        }

        [Function(nameof(GetLightCondition))]
        [OpenApiOperation(operationId: nameof(GetLightCondition), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<LightConditionVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<LightConditionVm>> GetLightCondition([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/LightCondition")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetLightConditionAsync(lang, filter);
        }

        [Function(nameof(GetLocation))]
        [OpenApiOperation(operationId: nameof(GetLocation), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<LocationVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<LocationVm>> GetLocation([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/Location")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;
            return await _lookupsRepository.GetLocationAsync(lang, filter);
        }


        [Function(nameof(GetMainTrackAuthorization))]
        [OpenApiOperation(operationId: nameof(GetMainTrackAuthorization), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<MainTrackAuthorizationVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<MainTrackAuthorizationVm>> GetMainTrackAuthorization([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/mainTrackAuthorization")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetMainTrackAuthorizationAsync(lang, filter);
        }

        [Function(nameof(GetMedicalCondition))]
        [OpenApiOperation(operationId: nameof(GetMedicalCondition), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<MedicalConditionVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<MedicalConditionVm>> GetMedicalCondition([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/medicalCondition")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetMedicalConditionAsync(lang, filter);
        }

        [Function(nameof(GetMetallurgy))]
        [OpenApiOperation(operationId: nameof(GetMetallurgy), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<MetallurgyVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<MetallurgyVm>> GetMetallurgy([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/metallurgy")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetMetallurgyAsync(lang, filter);
        }

        [Function(nameof(GetMotivePowerControl))]
        [OpenApiOperation(operationId: nameof(GetMotivePowerControl), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<MotivePowerControlVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<MotivePowerControlVm>> GetMotivePowerControl([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/motivePowerControl")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetMotivePowerControlAsync(lang, filter);
        }


        [Function(nameof(GetMovementControlType))]
        [OpenApiOperation(operationId: nameof(GetMovementControlType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<MovementControlTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<MovementControlTypeVm>> GetMovementControlType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/movementControlType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetMovementControlTypeAsync(lang, filter);
        }

        [Function(nameof(GetNonDgCargo))]
        [OpenApiOperation(operationId: nameof(GetNonDgCargo), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<NonDgCargoVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<NonDgCargoVm>> GetNonDgCargo(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/nonDgCargo")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetNonDGCargoAsync(lang, filter);
        }

        [Function(nameof(GetOccType))]
        [OpenApiOperation(operationId: nameof(GetOccType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<OccTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<OccTypeVm>> GetOccType(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/occType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetOccTypeAsync(lang, filter);
        }

        [Function(nameof(GetOtherReportsReceived))]
        [OpenApiOperation(operationId: nameof(GetOtherReportsReceived), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<OtherReportsReceivedVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<OtherReportsReceivedVm>> GetOtherReportsReceived(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/otherReportsReceived")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetOtherReportsReceivedAsync(lang, filter);
        }


        [Function(nameof(GetPartName))]
        [OpenApiOperation(operationId: nameof(GetPartName), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<PartNameVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<PartNameVm>> GetPartName([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/partName")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetPartNameAsync(lang, filter);
        }

        [Function(nameof(GetPrecipitationIntensity))]
        [OpenApiOperation(operationId: nameof(GetPrecipitationIntensity), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<PrecipitationIntensityVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<PrecipitationIntensityVm>> GetPrecipitationIntensity([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/precipitationIntensity")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetPrecipitationIntensityAsync(lang, filter);
        }

        [Function(nameof(GetPrecipitationType))]
        [OpenApiOperation(operationId: nameof(GetPrecipitationType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<PrecipitationTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<PrecipitationTypeVm>> GetPrecipitationType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/precipitationType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetPrecipitationTypeAsync(lang, filter);
        }


        [Function(nameof(GetProductType))]
        [OpenApiOperation(operationId: nameof(GetProductType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ProductTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ProductTypeVm>> GetProductType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/productType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetProductTypeAsync(lang, filter);
        }

        [Function(nameof(GetPropertyType))]
        [OpenApiOperation(operationId: nameof(GetPropertyType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<PropertyTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<PropertyTypeVm>> GetPropertyType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/propertyType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetPropertyTypeAsync(lang, filter);
        }

        [Function(nameof(GetProvince))]
        [OpenApiOperation(operationId: nameof(GetProvince), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ProvinceVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ProvinceVm>> GetProvince([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/province")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetProvinceAsync(lang, filter);
        }


        [Function(nameof(GetRailInstalled))]
        [OpenApiOperation(operationId: nameof(GetRailInstalled), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RailInstalledVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<RailInstalledVm>> GetRailInstalled([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/railInstalled")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetRailInstalledAsync(lang, filter);
        }

        [Function(nameof(GetRailManufacturer))]
        [OpenApiOperation(operationId: nameof(GetRailManufacturer), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RailManufacturerVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<RailManufacturerVm>> GetRailManufacturer([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/railManufacturer")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetRailManufacturerAsync(lang, filter);
        }

        [Function(nameof(GetRailType))]
        [OpenApiOperation(operationId: nameof(GetRailType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RailTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<RailTypeVm>> GetRailType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/railType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetRailTypeAsync(lang, filter);
        }


        [Function(nameof(GetRegion))]
        [OpenApiOperation(operationId: nameof(GetRegion), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RegionVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<RegionVm>> GetRegion([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/region")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetRegionAsync(lang, filter);
        }

        [Function(nameof(GetReleaseType))]
        [OpenApiOperation(operationId: nameof(GetReleaseType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ReleaseTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ReleaseTypeVm>> GetReleaseType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/releaseType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetReleaseTypeAsync(lang, filter);
        }

        [Function(nameof(GetReportingCo))]
        [OpenApiOperation(operationId: nameof(GetReportingCo), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ReportingCoVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ReportingCoVm>> GetReportingCo([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/reportingCo")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetReportingCoAsync(lang, filter);
        }


        [Function(nameof(GetReportedBy))]
        [OpenApiOperation(operationId: nameof(GetReportedBy), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ReportedByVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ReportedByVm>> GetReportedBy([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/reportedBy")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetReportedByAsync(lang, filter);
        }

        [Function(nameof(GetRoadCondition))]
        [OpenApiOperation(operationId: nameof(GetRoadCondition), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RoadConditionVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<RoadConditionVm>> GetRoadCondition([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/roadCondition")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetRoadConditionAsync(lang, filter);
        }

        [Function(nameof(GetRsType))]
        [OpenApiOperation(operationId: nameof(GetRsType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RsTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<RsTypeVm>> GetRsType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/rsType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetRsTypeAsync(lang, filter);
        }


        [Function(nameof(GetSbuType))]
        [OpenApiOperation(operationId: nameof(GetSbuType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SbuTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SbuTypeVm>> GetSbuType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/sbuType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetSbuTypeAsync(lang, filter);
        }

        [Function(nameof(GetShippingType))]
        [OpenApiOperation(operationId: nameof(GetShippingType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<ShippingTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<ShippingTypeVm>> GetShippingType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/shippingType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetShippingTypeAsync(lang, filter);
        }

        [Function(nameof(GetSignCondition))]
        [OpenApiOperation(operationId: nameof(GetSignCondition), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SignConditionVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SignConditionVm>> GetSignCondition([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/signCondition")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetSignConditionAsync(lang, filter);
        }


        [Function(nameof(GetSignalApplication))]
        [OpenApiOperation(operationId: nameof(GetSignalApplication), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SignalApplicationVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SignalApplicationVm>> GetSignalApplication([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/signalApplication")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetSignalApplicationAsync(lang, filter);
        }

        [Function(nameof(GetSignalType))]
        [OpenApiOperation(operationId: nameof(GetSignalType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SignalTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SignalTypeVm>> GetSignalType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/signalType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetSignalTypeAsync(lang, filter);
        }

        [Function(nameof(GetSillType))]
        [OpenApiOperation(operationId: nameof(GetSillType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SillTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SillTypeVm>> GetSillType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/sillType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetSillTypeAsync(lang, filter);
        }


        [Function(nameof(GetSkyCondition))]
        [OpenApiOperation(operationId: nameof(GetSkyCondition), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SkyConditionVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SkyConditionVm>> GetSkyCondition([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/skyCondition")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetSkyConditionAsync(lang, filter);
        }

        [Function(nameof(GetStation))]
        [OpenApiOperation(operationId: nameof(GetStation), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<StationVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<StationVm>> GetStation([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/station")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetStationAsync(lang, filter);
        }

        [Function(nameof(GetStationLastCertCar))]
        [OpenApiOperation(operationId: nameof(GetStationLastCertCar), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<StationLastCertCarVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<StationLastCertCarVm>> GetStationLastCertCar([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/stationLastCertCar")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetStationLastCertCarAsync(lang, filter);
        }


        [Function(nameof(GetStatsCategory))]
        [OpenApiOperation(operationId: nameof(GetStatsCategory), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<StatsCategoryVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<StatsCategoryVm>> GetStatsCategory([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/statsCategory")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetStatsCategoryAsync(lang, filter);
        }

        [Function(nameof(GetStructureType))]
        [OpenApiOperation(operationId: nameof(GetStructureType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<StructureTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<StructureTypeVm>> GetStructureType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/structureType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetStructureTypeAsync(lang, filter);
        }

        [Function(nameof(GetSubdName))]
        [OpenApiOperation(operationId: nameof(GetSubdName), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SubdNameVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SubdNameVm>> GetSubdName([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/subdName")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetSubdNameAsync(lang, filter);
        }


        [Function(nameof(GetSubdOwner))]
        [OpenApiOperation(operationId: nameof(GetSubdOwner), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SubdOwnerVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SubdOwnerVm>> GetSubdOwner([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/subdOwner")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetSubdOwnerAsync(lang, filter);
        }

        [Function(nameof(GetSubgradeType))]
        [OpenApiOperation(operationId: nameof(GetSubgradeType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SubgradeTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SubgradeTypeVm>> GetSubgradeType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/subgradeType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetSubgradeTypeAsync(lang, filter);
        }

        [Function(nameof(GetSwitchDir))]
        [OpenApiOperation(operationId: nameof(GetSwitchDir), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SwitchDirVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SwitchDirVm>> GetSwitchDir([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/switchDir")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetSwitchDirAsync(lang, filter);
        }


        [Function(nameof(GetSwitchPosition))]
        [OpenApiOperation(operationId: nameof(GetSwitchPosition), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<SwitchPositionVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<SwitchPositionVm>> GetSwitchPosition([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/switchPosition")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetSwitchPositionAsync(lang, filter);
        }

        [Function(nameof(GetTankSpecInit))]
        [OpenApiOperation(operationId: nameof(GetTankSpecInit), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TankSpecInitVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TankSpecInitVm>> GetTankSpecInit([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/tankSpecInit")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTankSpecInitAsync(lang, filter);
        }

        [Function(nameof(GetTankSpec))]
        [OpenApiOperation(operationId: nameof(GetTankSpec), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TankSpecVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TankSpecVm>> GetTankSpec([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/tankSpec")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTankSpecAsync(lang, filter);
        }


        [Function(nameof(GetTibs))]
        [OpenApiOperation(operationId: nameof(GetTibs), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TibsVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TibsVm>> GetTibs([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/tibs")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTibsAsync(lang, filter);
        }

        [Function(nameof(GetTieMaterialType))]
        [OpenApiOperation(operationId: nameof(GetTieMaterialType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TieMaterialTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TieMaterialTypeVm>> GetTieMaterialType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/tieMaterialType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTieMaterialTypeAsync(lang, filter);
        }

        [Function(nameof(GetTimezone))]
        [OpenApiOperation(operationId: nameof(GetTimezone), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TimezoneVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TimezoneVm>> GetTimezone([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/timezone")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTimezoneAsync(lang, filter);
        }


        [Function(nameof(GetTiePlateType))]
        [OpenApiOperation(operationId: nameof(GetTiePlateType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TiePlateTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TiePlateTypeVm>> GetTiePlateType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/tiePlateType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTiePlateTypeAsync(lang, filter);
        }

        [Function(nameof(GetTopography))]
        [OpenApiOperation(operationId: nameof(GetTopography), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TopographyVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TopographyVm>> GetTopography([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/topography")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTopographyAsync(lang, filter);
        }

        [Function(nameof(GetTrackFastenerType))]
        [OpenApiOperation(operationId: nameof(GetTrackFastenerType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrackFastenerTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TrackFastenerTypeVm>> GetTrackFastenerType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/trackFastenerType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTrackFastenerTypeAsync(lang, filter);
        }


        [Function(nameof(GetTrackGradient))]
        [OpenApiOperation(operationId: nameof(GetTrackGradient), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrackGradientVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TrackGradientVm>> GetTrackGradient([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/trackGradient")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTrackGradientAsync(lang, filter);
        }

        [Function(nameof(GetTrackInspectType))]
        [OpenApiOperation(operationId: nameof(GetTrackInspectType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrackInspectTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TrackInspectTypeVm>> GetTrackInspectType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/trackInspectType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTrackInspectTypeAsync(lang, filter);
        }

        [Function(nameof(GetTrackOwner))]
        [OpenApiOperation(operationId: nameof(GetTrackOwner), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrackOwnerVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TrackOwnerVm>> GetTrackOwner([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/trackOwner")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTrackOwnerAsync(lang, filter);
        }


        [Function(nameof(GetTrackType))]
        [OpenApiOperation(operationId: nameof(GetTrackType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrackTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TrackTypeVm>> GetTrackType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/trackType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTrackTypeAsync(lang, filter);
        }

        [Function(nameof(GetTrainControl))]
        [OpenApiOperation(operationId: nameof(GetTrainControl), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrainControlVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TrainControlVm>> GetTrainControl([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/trainControl")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTrainControlAsync(lang, filter);
        }

        [Function(nameof(GetTrainOperator))]
        [OpenApiOperation(operationId: nameof(GetTrainOperator), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrainOperatorVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TrainOperatorVm>> GetTrainOperator([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/trainOperator")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTrainOperatorAsync(lang, filter);
        }


        [Function(nameof(GetTrainType))]
        [OpenApiOperation(operationId: nameof(GetTrainType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrainTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TrainTypeVm>> GetTrainType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/trainType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTrainTypeAsync(lang, filter);
        }

        [Function(nameof(GetTrainVisibilityType))]
        [OpenApiOperation(operationId: nameof(GetTrainVisibilityType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrainVisibilityTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TrainVisibilityTypeVm>> GetTrainVisibilityType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/trainVisibilityType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTrainVisibilityTypeAsync(lang, filter);
        }

        [Function(nameof(GetTurnoutDir))]
        [OpenApiOperation(operationId: nameof(GetTurnoutDir), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TurnoutDirVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TurnoutDirVm>> GetTurnoutDir([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/turnoutDir")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTurnoutDirAsync(lang, filter);
        }


        [Function(nameof(GetTurnoutSwitchType))]
        [OpenApiOperation(operationId: nameof(GetTurnoutSwitchType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TurnoutSwitchTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<TurnoutSwitchTypeVm>> GetTurnoutSwitchType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/turnoutSwitchType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetTurnoutSwitchTypeAsync(lang, filter);
        }

        [Function(nameof(GetVehicleType))]
        [OpenApiOperation(operationId: nameof(GetVehicleType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<VehicleTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<VehicleTypeVm>> GetVehicleType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/vehicleType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetVehicleTypeAsync(lang, filter);
        }

        [Function(nameof(GetWaysideInstallType))]
        [OpenApiOperation(operationId: nameof(GetWaysideInstallType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WaysideInstallTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WaysideInstallTypeVm>> GetWaysideInstallType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/waysideInstallType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetWaysideInstallTypeAsync(lang, filter);
        }


        [Function(nameof(GetWeatherSource))]
        [OpenApiOperation(operationId: nameof(GetWeatherSource), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WeatherSourceVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WeatherSourceVm>> GetWeatherSource([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/weatherSource")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetWeatherSourceAsync(lang, filter);
        }

        [Function(nameof(GetWheelClass))]
        [OpenApiOperation(operationId: nameof(GetWheelClass), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WheelClassVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WheelClassVm>> GetWheelClass([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/wheelClass")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetWheelClassAsync(lang, filter);
        }

        [Function(nameof(GetWheelDiameter))]
        [OpenApiOperation(operationId: nameof(GetWheelDiameter), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WheelDiameterVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WheelDiameterVm>> GetWheelDiameter([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/wheelDiameter")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetWheelDiameterAsync(lang, filter);
        }


        [Function(nameof(GetWheelType))]
        [OpenApiOperation(operationId: nameof(GetWheelType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WheelTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WheelTypeVm>> GetWheelType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/wheelType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetWheelTypeAsync(lang, filter);
        }

        [Function(nameof(GetWind))]
        [OpenApiOperation(operationId: nameof(GetWind), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WindVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<WindVm>> GetWind([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/wind")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetWindAsync(lang, filter);
        }

        [Function(nameof(GetXingImpactType))]
        [OpenApiOperation(operationId: nameof(GetXingImpactType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<XingImpactTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<XingImpactTypeVm>> GetXingImpactType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/xingImpactType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetXingImpactTypeAsync(lang, filter);
        }


        [Function(nameof(GetXingLocation))]
        [OpenApiOperation(operationId: nameof(GetXingLocation), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<XingLocationVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<XingLocationVm>> GetXingLocation([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/xingLocation")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetXingLocationAsync(lang, filter);
        }

        [Function(nameof(GetXingRoadApproach))]
        [OpenApiOperation(operationId: nameof(GetXingRoadApproach), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<XingRoadApproachVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<XingRoadApproachVm>> GetXingRoadApproach([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/xingRoadApproach")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetXingRoadApproachAsync(lang, filter);
        }

        [Function(nameof(GetYardType))]
        [OpenApiOperation(operationId: nameof(GetYardType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<YardTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<YardTypeVm>> GetYardType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/yardType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter) ? outFilter : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetYardTypeAsync(lang, filter);
        }


        [Function(nameof(GetXingSightline))]
        [OpenApiOperation(operationId: nameof(GetXingSightline), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<XingSightlineVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<XingSightlineVm>> GetXingSightline(
    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/xingSightline")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetXingSightlineAsync(lang, filter);
        }

        [Function(nameof(GetXingType))]
        [OpenApiOperation(operationId: nameof(GetXingType), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<XingTypeVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<XingTypeVm>> GetXingType(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/xingType")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetXingTypeAsync(lang, filter);
        }

        [Function(nameof(GetYardName))]
        [OpenApiOperation(operationId: nameof(GetYardName), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<YardNameVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<YardNameVm>> GetYardName(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/yardName")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetYardNameAsync(lang, filter);
        }


        [Function(nameof(GetYardOwner))]
        [OpenApiOperation(operationId: nameof(GetYardOwner), tags: ["Lookups"])]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Query, Required = false, Type = typeof(LookupStatusFilter?))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<YardOwnerVm>))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<IEnumerable<YardOwnerVm>> GetYardOwner([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "lookups/yardOwner")] HttpRequestData req)
        {
            string lang = req.Query["lang"] ?? "en";
            LookupStatusFilter filter = Enum.TryParse(req.Query["filter"], true, out LookupStatusFilter outFilter)
                ? outFilter
                : LookupStatusFilter.ActiveOnly;

            return await _lookupsRepository.GetYardOwnerAsync(lang, filter);
        }


    }
}

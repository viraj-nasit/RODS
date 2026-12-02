using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using System.Net;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;
using static TSB.RODS.Data.Enumerations.Enums;
using ReferenceOccurrenceRepository = TSB.RODS.Data.Repositories.OccurrenceRepository;

namespace RODS.Functions.Functions
{
    public class OccurrencesFunction
    {
        private readonly ILogger<OccurrencesFunction> _logger;
        private readonly ReferenceOccurrenceRepository _occurrenceRepository;
        private readonly SubdivisionRepository _subdivisionRepository;

        public OccurrencesFunction(ILoggerFactory loggerFactory, ReferenceOccurrenceRepository occurrenceRepository, SubdivisionRepository subdivisionRepository)
        {
            _logger = loggerFactory.CreateLogger<OccurrencesFunction>();
            _occurrenceRepository = occurrenceRepository;
            _subdivisionRepository = subdivisionRepository;
        }


        [Function(nameof(GetStationLByProvince))]
        [OpenApiOperation(operationId: nameof(GetStationLByProvince), tags: ["Occurences"])]
        [OpenApiParameter(name: "provId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<StationVm>))]
        public async Task<IEnumerable<StationVm>> GetStationLByProvince([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/GetStationLByProvince/{provId}")] HttpRequestData req,
           int provId)
        {
            return await _occurrenceRepository.GetStationLByProvinceAsync(provId);
        }


        [Function(nameof(GetCitiesByProvince))]
        [OpenApiOperation(operationId: nameof(GetCitiesByProvince), tags: ["Occurences"])]
        [OpenApiParameter(name: "provId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<CityTownVm>))]
        public async Task<IEnumerable<CityTownVm>> GetCitiesByProvince([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/GetCitiesByProvince/{provId}")] HttpRequestData req,
           int provId)
        {
            return await _occurrenceRepository.GetCitiesByProvinceAsync(provId);
        }

        [Function(nameof(GetAccIncByOccType))]

        [OpenApiOperation(operationId: nameof(GetAccIncByOccType), tags: ["Occurences"])]
        [OpenApiParameter(name: "occTypeId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Query, Required = false, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<AccIncTypeVm>))]
        public async Task<IEnumerable<AccIncTypeVm>> GetAccIncByOccType([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/GetAccIncByOccType/{occTypeId}")] HttpRequestData req,
          int occTypeId)
        {
            return await _occurrenceRepository.GetAccIncByOccTypeAsync(occTypeId, req.Query["lang"] ?? "en");
        }

        [Function(nameof(GetCauseByFRACode))]

        [OpenApiOperation(operationId: nameof(GetCauseByFRACode), tags: ["Occurences"])]
        [OpenApiParameter(name: "fraCode", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(CauseCodeVm))]
        public CAUSE_CODE_L GetCauseByFRACode([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/GetCauseByFRACode/{fraCode}")] HttpRequestData req,
        string fraCode)
        {
            return _occurrenceRepository.GetCauseByFRACode(fraCode);
        }

        [Function(nameof(GetOCCURRENCE))]
        [OpenApiOperation(operationId: nameof(GetOCCURRENCE), tags: ["Occurences"])]
        [OpenApiParameter(name: "OCC_NO", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(OccurrenceVm))]
        public async Task<OccurrenceVm?> GetOCCURRENCE([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/{OCC_NO}")] HttpRequestData req,
      string OCC_NO)
        {
            return await _occurrenceRepository.GetOccurrenceAsync(OCC_NO);
        }

        [Function(nameof(CreateOccurrenceOccService))]
        [OpenApiOperation(operationId: nameof(CreateOccurrenceOccService))]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(CreateOccurrenceRequestVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(CreateOccurrenceResponseVm))]
        public async Task<CreateOccurrenceResponseVm> CreateOccurrenceOccService([HttpTrigger(AuthorizationLevel.Anonymous, "post",
            Route = "occurrence/CreateOccurrenceOccService")] HttpRequestData req, [FromBody] CreateOccurrenceRequestVm occVM)
        {
            return await _occurrenceRepository.CreateOccurrenceOccServiceAsync(occVM);
        }

        [Function(nameof(UpdateOccurrenceOccService))]
        [OpenApiOperation(operationId: nameof(UpdateOccurrenceOccService))]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(OccurrenceVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<HttpResponseData> UpdateOccurrenceOccService([HttpTrigger(AuthorizationLevel.Anonymous, "put",
            Route = "occurrence/UpdateOccurrenceOccService")] HttpRequestData req, [FromBody] OccurrenceVm occVM)
        {
            var result = await _occurrenceRepository.UpdateOccurrenceOccServiceAsync(occVM);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(result);

            return response;
        }

        [Function(nameof(SPO_GetOccurrenceSymmaryByNo))]
        [OpenApiOperation(operationId: nameof(SPO_GetOccurrenceSymmaryByNo))]
        [OpenApiParameter(name: "occNo", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string))]
        public async Task<HttpResponseData> SPO_GetOccurrenceSymmaryByNo([HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "Occurrence/SPO_GetOccurrenceSymmaryByNo/{occNo}")] HttpRequestData req, string? occNo)
        {
            string? result = await _occurrenceRepository.GetOccurrenceSymmaryByNo(occNo);
            result ??= string.Empty; // Ensure result is not null
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");

            // Return the string as a JSON-encoded string
            await response.WriteStringAsync(JsonConvert.SerializeObject(result));

            return response;
        }

        [Function(nameof(Closeout))]
        [OpenApiOperation(operationId: nameof(Closeout), tags: ["Occurences"])]
        [OpenApiParameter(name: "OCC_NO", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> Closeout([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "Occurrence/closeout/{OCC_NO}")] HttpRequestData req,
string OCC_NO)
        {
            return await _occurrenceRepository.Closeout(OCC_NO);
        }

        [Function(nameof(GetSubdNameByOwner))]
        [OpenApiOperation(operationId: nameof(GetSubdNameByOwner), tags: ["Occurences"])]
        [OpenApiParameter(name: "subdOwnerId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "filter", In = ParameterLocation.Path, Required = true, Type = typeof(LookupStatusFilter))]
        [OpenApiParameter(name: "lang", In = ParameterLocation.Path, Required = true, Type = typeof(string))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<SubdNameVm>))]
        public async Task<List<SubdNameVm>> GetSubdNameByOwner([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/GetSubdNameByOwner/{subdOwnerId}/{filter}/{isThreadEng}")] HttpRequestData req,
            int subdOwnerId, LookupStatusFilter filter, string lang = "en")
        {
            return await _subdivisionRepository.GetSubdNameByOwnerAsync(subdOwnerId, filter, lang);
        }

        [Function(nameof(GetCityById))]
        [OpenApiOperation(operationId: nameof(GetCityById), tags: ["Occurences"])]
        [OpenApiParameter(name: "cityId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(CityTownVm))]
        public async Task<CITY_TOWN_L?> GetCityById([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/GetCityById/{cityId}")] HttpRequestData req,
   int cityId)
        {
            return await _occurrenceRepository.GetCityById(cityId);
        }

        [Function(nameof(GetCauseByCauseCode))]
        [OpenApiOperation(operationId: nameof(GetCauseByCauseCode), tags: ["Occurences"])]
        [OpenApiParameter(name: "causeCodeId", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(CauseCodeVm))]
        public async Task<CAUSE_CODE_L?> GetCauseByCauseCode([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Occurrence/GetCauseByCauseCode/{causeCodeId}")] HttpRequestData req,
   int causeCodeId)
        {
            return await _occurrenceRepository.GetCauseByCauseCode(causeCodeId);
        }

        [Function(nameof(DeleteContributingCauseCode))]
        [OpenApiOperation(operationId: nameof(DeleteContributingCauseCode), tags: ["Occurences"])]
        [OpenApiParameter(name: "occ_id", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "cause_code_id", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> DeleteContributingCauseCode([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "Occurrence/ContributingCauseCode/{occ_id}/{cause_code_id}")] HttpRequestData req,
  int occ_id, int cause_code_id)
        {
            return await _occurrenceRepository.DeleteContributingCauseCode(occ_id, cause_code_id);
        }

        [Function(nameof(InsertContributingCauseCode))]
        [OpenApiOperation(operationId: nameof(InsertContributingCauseCode), tags: ["Occurences"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ContributingCauseCodesVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> InsertContributingCauseCode([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "Occurrence/ContributingCauseCode")] HttpRequestData req,
[FromBody] ContributingCauseCodesVm ccc)
        {
            return await _occurrenceRepository.InsertContributingCauseCode(ccc);
        }
    }
}

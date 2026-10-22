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
    public class MedicalIndividualFunction
    {
        private readonly ILogger<MedicalIndividualFunction> _logger;
        private readonly MedicalIndividualRepository _medicalIndividualRepository;

        public MedicalIndividualFunction(ILoggerFactory loggerFactory, MedicalIndividualRepository medicalIndividualRepository)
        {
            _logger = loggerFactory.CreateLogger<MedicalIndividualFunction>();
            _medicalIndividualRepository = medicalIndividualRepository;
        }


        [Function(nameof(GetMedicalIndividualList))]
        [OpenApiOperation(operationId: nameof(GetMedicalIndividualList), tags: ["Medical Individual"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<MedicalIndividualVm>))]
        public async Task<IEnumerable<MedicalIndividualVm>> GetMedicalIndividualList([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "medical-individual/{OCC_ID}")] HttpRequestData req,
int OCC_ID)
        {
            return await _medicalIndividualRepository.GetMedicalIndividualList(OCC_ID);
        }

        [Function(nameof(GetMedicalIndividual))]
        [OpenApiOperation(operationId: nameof(GetMedicalIndividual), tags: ["Medical Individual"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "MEDICAL_INDIVIDUAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(MedicalIndividualVm))]
        public async Task<MedicalIndividualVm> GetMedicalIndividual([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "medical-individual/{OCC_ID}/{MEDICAL_INDIVIDUAL_SEQ}")] HttpRequestData req,
int OCC_ID, int MEDICAL_INDIVIDUAL_SEQ)
        {
            return await _medicalIndividualRepository.GetMedicalIndividual(OCC_ID, MEDICAL_INDIVIDUAL_SEQ);
        }


        [Function(nameof(UpdateMEDICAL_INDIVIDUAL))]
        [OpenApiOperation(operationId: nameof(UpdateMEDICAL_INDIVIDUAL), tags: ["Medical Individual"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(MedicalIndividualVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateMEDICAL_INDIVIDUAL([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "medical-individual")] HttpRequestData req,
     [FromBody] MedicalIndividualVm medical)
        {
            return await _medicalIndividualRepository.UpdateMEDICAL_INDIVIDUAL(medical);
        }

        [Function(nameof(InsertMEDICAL_INDIVIDUAL))]
        [OpenApiOperation(operationId: nameof(InsertMEDICAL_INDIVIDUAL), tags: ["Medical Individual"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(MedicalIndividualVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> InsertMEDICAL_INDIVIDUAL([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "medical-individual")] HttpRequestData req,
     [FromBody] MedicalIndividualVm medical)
        {
            return await _medicalIndividualRepository.InsertMEDICAL_INDIVIDUAL(medical);
        }


        [Function(nameof(DeleteMEDICAL_INDIVIDUAL))]
        [OpenApiOperation(operationId: nameof(DeleteMEDICAL_INDIVIDUAL), tags: ["Medical Individual"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "MEDICAL_INDIVIDUAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> DeleteMEDICAL_INDIVIDUAL([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "medical-individual/{OCC_ID}/{MEDICAL_INDIVIDUAL_SEQ}")] HttpRequestData req,
int OCC_ID, int MEDICAL_INDIVIDUAL_SEQ)
        {
            return await _medicalIndividualRepository.DeleteMEDICAL_INDIVIDUAL(OCC_ID, MEDICAL_INDIVIDUAL_SEQ);
        }

    }
}

using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Net;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;
using OccurrenceRepository = TSB.RODS.Data.Repositories.OccurrenceRepository;

namespace RODS.Functions.Functions
{
    public class RollingStockFunction
    {
        private readonly ILogger<RollingStockFunction> _logger;
        private readonly RollingStockRepository _rollingStockRepository;
        private readonly SecurityRepository _securityRepository;
        private readonly OccurrenceRepository _occurrenceRepository;
        private readonly CassRepository _cassRepository;

        public RollingStockFunction(
            ILoggerFactory loggerFactory,
            RollingStockRepository rollingStockRepository,
            SecurityRepository securityRepository,
            OccurrenceRepository occurrenceRepository,
            CassRepository cassRepository)
        {
            _logger = loggerFactory.CreateLogger<RollingStockFunction>();
            _rollingStockRepository = rollingStockRepository;
            _securityRepository = securityRepository;
            _occurrenceRepository = occurrenceRepository;
            _cassRepository = cassRepository;
        }



        #region rollin stock
        [Function(nameof(GetRollingStocks))]
        [OpenApiOperation(operationId: nameof(GetRollingStocks), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RollingStockVm>))]
        public async Task<IEnumerable<RollingStockVm>> GetRollingStocks([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "rolling-stock/{OCC_ID}/{TRAIN_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ)
        {
            return (await _rollingStockRepository.GetRollingStocks(OCC_ID, TRAIN_SEQ)).Select(w => new RollingStockVm(w));
        }

        [Function(nameof(GetRollingStock))]
        [OpenApiOperation(operationId: nameof(GetRollingStock), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_INITIAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(RollingStockVm))]
        public async Task<RollingStockVm> GetRollingStock([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "rolling-stock/{OCC_ID}/{TRAIN_SEQ}/{RS_INITIAL_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return new RollingStockVm(await _rollingStockRepository.GetRollingStock(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ));
        }

        [Function(nameof(InsertROLLING_STOCK))]
        [OpenApiOperation(operationId: nameof(InsertROLLING_STOCK), tags: ["Rolling Stock"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RollingStockVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> InsertROLLING_STOCK([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "rolling-stock")] HttpRequestData req,
[FromBody] RollingStockVm rollingStock)
        {
            return await _rollingStockRepository.InsertROLLING_STOCK(rollingStock.ToEntity());
        }


        [Function(nameof(UpdateROLLING_STOCK))]
        [OpenApiOperation(operationId: nameof(UpdateROLLING_STOCK), tags: ["Rolling Stock"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RollingStockVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateROLLING_STOCK([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "rolling-stock")] HttpRequestData req,
[FromBody] RollingStockVm rollingStock)
        {
            return await _rollingStockRepository.UpdateROLLING_STOCK(rollingStock.ToEntity());
        }

        [Function(nameof(DeleteROLLING_STOCK))]
        [OpenApiOperation(operationId: nameof(DeleteROLLING_STOCK), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_INITIAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> DeleteROLLING_STOCK([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "rolling-stock/{OCC_ID}/{TRAIN_SEQ}/{RS_INITIAL_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return await _rollingStockRepository.DeleteROLLING_STOCK(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ);
        }
        #endregion


        #region evacuation

        [Function(nameof(GetEvacuations))]
        [OpenApiOperation(operationId: nameof(GetEvacuations), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_INITIAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<RSEvacuationVm>))]
        public async Task<IEnumerable<RSEvacuationVm>> GetEvacuations([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "rolling-stock/rs-evacuation/{OCC_ID}/{TRAIN_SEQ}/{RS_INITIAL_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return (await _rollingStockRepository.GetEvacuations(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ)).Select(w => new RSEvacuationVm(w));
        }

        [Function(nameof(GetEvacuation))]
        [OpenApiOperation(operationId: nameof(GetEvacuation), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_INITIAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_EVACUATION_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(RSEvacuationVm))]
        public async Task<RSEvacuationVm> GetEvacuation([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "rolling-stock/rs-evacuation/{OCC_ID}/{TRAIN_SEQ}/{RS_INITIAL_SEQ}/{RS_EVACUATION_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ, int RS_EVACUATION_SEQ)
        {
            return new RSEvacuationVm(await _rollingStockRepository.GetEvacuation(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ, RS_EVACUATION_SEQ));
        }

        [Function(nameof(InsertRS_EVACUATION))]
        [OpenApiOperation(operationId: nameof(InsertRS_EVACUATION), tags: ["Rolling Stock"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RSEvacuationVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> InsertRS_EVACUATION([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "rolling-stock/rs-evacuation")] HttpRequestData req,
[FromBody] RSEvacuationVm evacuation)
        {
            return await _rollingStockRepository.InsertRS_EVACUATION(evacuation.ToEntity());
        }

        [Function(nameof(UpdateRS_EVACUATION))]
        [OpenApiOperation(operationId: nameof(UpdateRS_EVACUATION), tags: ["Rolling Stock"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RSEvacuationVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateRS_EVACUATION([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "rolling-stock/rs-evacuation")] HttpRequestData req,
[FromBody] RSEvacuationVm evacuation)
        {
            return await _rollingStockRepository.UpdateRS_EVACUATION(evacuation.ToEntity());
        }

        [Function(nameof(DeleteRS_EVACUATION))]
        [OpenApiOperation(operationId: nameof(DeleteRS_EVACUATION), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_INITIAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_EVACUATION_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> DeleteRS_EVACUATION([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "rolling-stock/rs-evacuation/{OCC_ID}/{TRAIN_SEQ}/{RS_INITIAL_SEQ}/{RS_EVACUATION_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ, int RS_EVACUATION_SEQ)
        {
            return await _rollingStockRepository.DeleteRS_EVACUATION(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ, RS_EVACUATION_SEQ);
        }
        #endregion


        #region emergency equipment
        [Function(nameof(GetEmergencyEquipments))]
        [OpenApiOperation(operationId: nameof(GetEmergencyEquipments), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_INITIAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<EmergencyEquipmentVm>))]
        public async Task<IEnumerable<EmergencyEquipmentVm>> GetEmergencyEquipments([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "rolling-stock/emergency-equipment/{OCC_ID}/{TRAIN_SEQ}/{RS_INITIAL_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return (await _rollingStockRepository.GetEmergencyEquipments(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ)).Select(w => new EmergencyEquipmentVm(w));
        }

        [Function(nameof(GetEmergencyEquipmentByOccId))]
        [OpenApiOperation(operationId: nameof(GetEmergencyEquipmentByOccId), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_INITIAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "EMERGENCY_EQUIPMENT_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(EmergencyEquipmentVm))]
        public async Task<EmergencyEquipmentVm> GetEmergencyEquipmentByOccId([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "rolling-stock/emergency-equipment/{OCC_ID}/{TRAIN_SEQ}/{RS_INITIAL_SEQ}/{EMERGENCY_EQUIPMENT_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ, int EMERGENCY_EQUIPMENT_SEQ)
        {
            return new EmergencyEquipmentVm(await _rollingStockRepository.GetEmergencyEquipmentByOccIdAsync(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ, EMERGENCY_EQUIPMENT_SEQ));
        }

        [Function(nameof(InsertEMERGENCY_EQUIPMENT))]
        [OpenApiOperation(operationId: nameof(InsertEMERGENCY_EQUIPMENT), tags: ["Rolling Stock"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(EmergencyEquipmentVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> InsertEMERGENCY_EQUIPMENT([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "rolling-stock/emergency-equipment")] HttpRequestData req,
[FromBody] EmergencyEquipmentVm ee)
        {
            return await _rollingStockRepository.InsertEMERGENCY_EQUIPMENT(ee.ToEntity());
        }

        [Function(nameof(UpdateEMERGENCY_EQUIPMENT))]
        [OpenApiOperation(operationId: nameof(UpdateEMERGENCY_EQUIPMENT), tags: ["Rolling Stock"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(EmergencyEquipmentVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateEMERGENCY_EQUIPMENT([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "rolling-stock/emergency-equipment")] HttpRequestData req,
[FromBody] EmergencyEquipmentVm ee)
        {
            return await _rollingStockRepository.UpdateEMERGENCY_EQUIPMENT(ee.ToEntity());
        }

        [Function(nameof(DeleteEMERGENCY_EQUIPMENT))]
        [OpenApiOperation(operationId: nameof(DeleteEMERGENCY_EQUIPMENT), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_INITIAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_EVACUATION_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> DeleteEMERGENCY_EQUIPMENT([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "rolling-stock/emergency-equipment/{OCC_ID}/{TRAIN_SEQ}/{RS_INITIAL_SEQ}/{RS_EVACUATION_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ, int RS_EVACUATION_SEQ)
        {
            return await _rollingStockRepository.DeleteEMERGENCY_EQUIPMENT(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ, RS_EVACUATION_SEQ);
        }
        #endregion

        #region crashworthiness
        [Function(nameof(GetCRASHWORTHINESS))]
        [OpenApiOperation(operationId: nameof(GetCRASHWORTHINESS), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_INITIAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(CrashworthinessVm))]
        public async Task<CrashworthinessVm> GetCRASHWORTHINESS([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "rolling-stock/crashworthiness/{OCC_ID}/{TRAIN_SEQ}/{RS_INITIAL_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return new CrashworthinessVm(await _rollingStockRepository.GetCRASHWORTHINESS(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ));
        }


        [Function(nameof(UpdateCRASHWORTHINESS))]
        [OpenApiOperation(operationId: nameof(UpdateCRASHWORTHINESS), tags: ["Rolling Stock"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(CrashworthinessVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateCRASHWORTHINESS([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "rolling-stock/crashworthiness")] HttpRequestData req,
[FromBody] CrashworthinessVm e)
        {
            return await _rollingStockRepository.UpdateCRASHWORTHINESS(e.ToEntity());
        }
        #endregion


        #region equipment

        [Function(nameof(GetEQUIPMENT))]
        [OpenApiOperation(operationId: nameof(GetEQUIPMENT), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_INITIAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(EquipmentVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.Forbidden, contentType: "application/json", bodyType: typeof(EquipmentScreenErrorVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.NotFound, contentType: "application/json", bodyType: typeof(EquipmentScreenErrorVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(EquipmentScreenErrorVm))]
        public async Task<HttpResponseData> GetEQUIPMENT(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "rolling-stock/equipment/{OCC_ID}/{TRAIN_SEQ}/{RS_INITIAL_SEQ}")] HttpRequestData req,
            int OCC_ID,
            int TRAIN_SEQ,
            int RS_INITIAL_SEQ,
            CancellationToken cancellationToken)
        {
            try
            {
                var requestedOccurrence = await _occurrenceRepository.GetOccurrenceAsync(OCC_ID)
                    ?? throw new KeyNotFoundException("Occurrence not found.");
                await OccurrenceScreenAccess.ResolveAsync(
                    req, string.Empty, requestedOccurrence.OccNo, _securityRepository, _occurrenceRepository, _cassRepository, cancellationToken);

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteAsJsonAsync(
                    new EquipmentVm(await _rollingStockRepository.GetEQUIPMENT(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ)),
                    cancellationToken);
                return response;
            }
            catch (UnauthorizedAccessException)
            {
                return await EquipmentError(req, HttpStatusCode.Forbidden, "equipment_no_access", cancellationToken);
            }
            catch (KeyNotFoundException)
            {
                return await EquipmentError(req, HttpStatusCode.NotFound, "equipment_not_found", cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Unable to load Equipment.");
                return await EquipmentError(req, HttpStatusCode.InternalServerError, "equipment_load_failed", cancellationToken);
            }
        }




        [Function(nameof(UpdateEQUIPMENT))]
        [OpenApiOperation(operationId: nameof(UpdateEQUIPMENT), tags: ["Rolling Stock"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(EquipmentVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.BadRequest, contentType: "application/json", bodyType: typeof(EquipmentScreenErrorVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.Forbidden, contentType: "application/json", bodyType: typeof(EquipmentScreenErrorVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.NotFound, contentType: "application/json", bodyType: typeof(EquipmentScreenErrorVm))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(EquipmentScreenErrorVm))]
        public async Task<HttpResponseData> UpdateEQUIPMENT(
            [HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "rolling-stock/equipment")] HttpRequestData req,
            [FromBody] EquipmentVm e,
            CancellationToken cancellationToken)
        {
            try
            {
                if (e is null) throw new ArgumentException("equipment_invalid_value");
                var (occurrence, canWrite, auditUser) = await OccurrenceScreenAccess.ResolveAsync(
                    req, string.Empty, e.OCC_NO, _securityRepository, _occurrenceRepository, _cassRepository, cancellationToken);
                if (!canWrite) throw new UnauthorizedAccessException();

                await _rollingStockRepository.SaveEquipmentScreenAsync(
                    occurrence.OccId, occurrence.OccNo, occurrence.OccDt, e, auditUser, cancellationToken);
                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteAsJsonAsync(true, cancellationToken);
                return response;
            }
            catch (UnauthorizedAccessException)
            {
                return await EquipmentError(req, HttpStatusCode.Forbidden, "equipment_no_access", cancellationToken);
            }
            catch (KeyNotFoundException)
            {
                return await EquipmentError(req, HttpStatusCode.NotFound, "equipment_not_found", cancellationToken);
            }
            catch (ArgumentException ex)
            {
                return await EquipmentError(req, HttpStatusCode.BadRequest, ex.Message, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Unable to update Equipment.");
                return await EquipmentError(req, HttpStatusCode.InternalServerError, "equipment_save_failed", cancellationToken);
            }
        }


        #endregion

        private static async Task<HttpResponseData> EquipmentError(
            HttpRequestData req, HttpStatusCode status, string error, CancellationToken cancellationToken)
        {
            var response = req.CreateResponse(status);
            await response.WriteAsJsonAsync(new EquipmentScreenErrorVm { Error = error }, cancellationToken);
            return response;
        }

        #region DGCargo

        [Function(nameof(GetDG_CARGO))]
        [OpenApiOperation(operationId: nameof(GetDG_CARGO), tags: ["Rolling Stock"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "RS_INITIAL_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(DGCargoVm))]
        public async Task<DGCargoVm> GetDG_CARGO([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "rolling-stock/dg-cargo/{OCC_ID}/{TRAIN_SEQ}/{RS_INITIAL_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int RS_INITIAL_SEQ)
        {
            return new DGCargoVm(await _rollingStockRepository.GetDG_CARGO(OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ));
        }

        [Function(nameof(UpdateDG_CARGO))]
        [OpenApiOperation(operationId: nameof(UpdateDG_CARGO), tags: ["Rolling Stock"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(DGCargoVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateDG_CARGO([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "rolling-stock/dg-cargo")] HttpRequestData req,
[FromBody] DGCargoVm e)
        {
            return await _rollingStockRepository.UpdateDG_CARGO(e.ToEntity());
        }

        #endregion
    }
}

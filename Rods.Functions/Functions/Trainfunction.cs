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
    public class TrainFunction
    {
        private readonly ILogger<TrainFunction> _logger;
        private readonly TrainRepository _trainRepository;

        public TrainFunction(ILoggerFactory loggerFactory, TrainRepository trainRepository)
        {
            _logger = loggerFactory.CreateLogger<TrainFunction>();
            _trainRepository = trainRepository;
        }

        [Function(nameof(GetTrains))]
        [OpenApiOperation(operationId: nameof(GetTrains), tags: ["Train"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrainVm>))]
        public async Task<IEnumerable<TrainVm>> GetTrains([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "train/{OCC_ID}")] HttpRequestData req,
int OCC_ID)
        {
            return (await _trainRepository.GetTrains(OCC_ID)).Select(t => new TrainVm(t));
        }

        [Function(nameof(GetTrain))]
        [OpenApiOperation(operationId: nameof(GetTrain), tags: ["Train"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(TrainVm))]
        public async Task<TrainVm> GetTrain([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "train/{OCC_ID}/{TRAIN_SEQ}")] HttpRequestData req,
 int OCC_ID, int TRAIN_SEQ)
        {
            return new TrainVm(await _trainRepository.GetTrain(OCC_ID, TRAIN_SEQ));
        }

        [Function(nameof(UpdateTrain))]
        [OpenApiOperation(operationId: nameof(UpdateTrain), tags: ["Train"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrainVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public bool UpdateTrain([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "train")] HttpRequestData req,
     [FromBody] TrainVm train)
        {
            return _trainRepository.UpdateTRAIN(train.ToEntity());
        }

        [Function(nameof(DeleteTRAIN))]
        [OpenApiOperation(operationId: nameof(DeleteTRAIN), tags: ["Train"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> DeleteTRAIN([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "train/{OCC_ID}/{TRAIN_SEQ}")] HttpRequestData req,
 int OCC_ID, int TRAIN_SEQ)
        {
            return await _trainRepository.DeleteTRAIN(OCC_ID, TRAIN_SEQ);
        }


        #region operation
        [Function(nameof(GetTrainOperation))]
        [OpenApiOperation(operationId: nameof(GetTrainOperation), tags: ["Train"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(TrainOperationVm))]
        public async Task<TrainOperationVm> GetTrainOperation([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "train/operation/{OCC_ID}/{TRAIN_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ)
        {
            return new TrainOperationVm(await _trainRepository.GetTrainOperation(OCC_ID, TRAIN_SEQ));
        }

        [Function(nameof(UpdateTrainOperation))]
        [OpenApiOperation(operationId: nameof(UpdateTrainOperation), tags: ["Train"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrainOperationVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateTrainOperation([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "train/operation")] HttpRequestData req,
   [FromBody] TrainOperationVm trainOperation)
        {
            return await _trainRepository.UpdateTRAIN_OPERATION(trainOperation.ToEntity());
        }
        #endregion


        #region signal

        [Function(nameof(GetTrainSignal))]
        [OpenApiOperation(operationId: nameof(GetTrainSignal), tags: ["Train"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(SignalVm))]
        public async Task<SignalVm> GetTrainSignal([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "train/signal/{OCC_ID}/{TRAIN_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ)
        {
            return new SignalVm(await _trainRepository.GetTrainSignal(OCC_ID, TRAIN_SEQ));
        }

        [Function(nameof(UpdateSIGNALS))]
        [OpenApiOperation(operationId: nameof(UpdateSIGNALS), tags: ["Train"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(SignalVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateSIGNALS([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "train/signal")] HttpRequestData req,
  [FromBody] SignalVm trainOperation)
        {
            return await _trainRepository.UpdateSIGNALS(trainOperation.ToEntity());
        }
        #endregion
        #region wayside equipment
        [Function(nameof(GetWaysideEquipments))]
        [OpenApiOperation(operationId: nameof(GetWaysideEquipments), tags: ["Train"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<WaysideEquipmentVm>))]
        public async Task<IEnumerable<WaysideEquipmentVm>> GetWaysideEquipments([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "train/wayside-equipment/{OCC_ID}/{TRAIN_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ)
        {
            return (await _trainRepository.GetWaysideEquipments(OCC_ID, TRAIN_SEQ)).Select(w => new WaysideEquipmentVm(w));
        }

        [Function(nameof(GetWaysideEquipment))]
        [OpenApiOperation(operationId: nameof(GetWaysideEquipment), tags: ["Train"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "WAYSIDE_EQUIPMENT_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(WaysideEquipmentVm))]
        public async Task<WaysideEquipmentVm> GetWaysideEquipment([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "train/wayside-equipment/{OCC_ID}/{TRAIN_SEQ}/{WAYSIDE_EQUIPMENT_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int WAYSIDE_EQUIPMENT_SEQ)
        {
            return new WaysideEquipmentVm(await _trainRepository.GetWaysideEquipment(OCC_ID, TRAIN_SEQ, WAYSIDE_EQUIPMENT_SEQ));
        }

        [Function(nameof(InsertWAYSIDE_EQUIPMENT))]
        [OpenApiOperation(operationId: nameof(InsertWAYSIDE_EQUIPMENT), tags: ["Train"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(WaysideEquipmentVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> InsertWAYSIDE_EQUIPMENT([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "train/wayside-equipment")] HttpRequestData req,
[FromBody] WaysideEquipmentVm waysideEquipment)
        {
            return await _trainRepository.InsertWAYSIDE_EQUIPMENT(waysideEquipment.ToEntity());
        }


        [Function(nameof(UpdateWAYSIDE_EQUIPMENT))]
        [OpenApiOperation(operationId: nameof(UpdateWAYSIDE_EQUIPMENT), tags: ["Train"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(WaysideEquipmentVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateWAYSIDE_EQUIPMENT([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "train/wayside-equipment")] HttpRequestData req,
[FromBody] WaysideEquipmentVm waysideEquipment)
        {
            return await _trainRepository.UpdateWAYSIDE_EQUIPMENT(waysideEquipment.ToEntity());
        }

        [Function(nameof(DeleteWAYSIDE_EQUIPMENT))]
        [OpenApiOperation(operationId: nameof(DeleteWAYSIDE_EQUIPMENT), tags: ["Train"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "WAYSIDE_EQUIPMENT_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> DeleteWAYSIDE_EQUIPMENT([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "train/wayside-equipment/{OCC_ID}/{TRAIN_SEQ}/{WAYSIDE_EQUIPMENT_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int WAYSIDE_EQUIPMENT_SEQ)
        {
            return await _trainRepository.DeleteWAYSIDE_EQUIPMENT(OCC_ID, TRAIN_SEQ, WAYSIDE_EQUIPMENT_SEQ);
        }
        #endregion
        #region crew
        [Function(nameof(GetCrewMembers))]
        [OpenApiOperation(operationId: nameof(GetCrewMembers), tags: ["Train"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(IEnumerable<TrainCrewVm>))]
        public async Task<IEnumerable<TrainCrewVm>> GetCrewMembers([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "train/crew/{OCC_ID}/{TRAIN_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ)
        {
            return (await _trainRepository.GetCrewMembers(OCC_ID, TRAIN_SEQ)).Select(w => new TrainCrewVm(w));
        }

        [Function(nameof(GetCrewMember))]
        [OpenApiOperation(operationId: nameof(GetCrewMember), tags: ["Train"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "CREW_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(TrainCrewVm))]
        public async Task<TrainCrewVm> GetCrewMember([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "train/crew/{OCC_ID}/{TRAIN_SEQ}/{CREW_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int CREW_SEQ)
        {
            return new TrainCrewVm(await _trainRepository.GetCrewMember(OCC_ID, TRAIN_SEQ, CREW_SEQ));
        }

        [Function(nameof(InsertTRAIN_CREW))]
        [OpenApiOperation(operationId: nameof(InsertTRAIN_CREW), tags: ["Train"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrainCrewVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> InsertTRAIN_CREW([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "train/crew")] HttpRequestData req,
[FromBody] TrainCrewVm crew)
        {
            return await _trainRepository.InsertTRAIN_CREW(crew.ToEntity());
        }


        [Function(nameof(UpdateTRAIN_CREW))]
        [OpenApiOperation(operationId: nameof(UpdateTRAIN_CREW), tags: ["Train"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrainCrewVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> UpdateTRAIN_CREW([HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "train/crew")] HttpRequestData req,
[FromBody] TrainCrewVm crew)
        {
            return await _trainRepository.UpdateTRAIN_CREW(crew.ToEntity());
        }

        [Function(nameof(DeleteTRAIN_CREW))]
        [OpenApiOperation(operationId: nameof(DeleteTRAIN_CREW), tags: ["Train"])]
        [OpenApiParameter(name: "OCC_ID", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "TRAIN_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiParameter(name: "CREW_SEQ", In = ParameterLocation.Path, Required = true, Type = typeof(int))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        public async Task<bool> DeleteTRAIN_CREW([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "train/crew/{OCC_ID}/{TRAIN_SEQ}/{CREW_SEQ}")] HttpRequestData req,
int OCC_ID, int TRAIN_SEQ, int CREW_SEQ)
        {
            return await _trainRepository.DeleteTRAIN_CREW(OCC_ID, TRAIN_SEQ, CREW_SEQ);
        }
        #endregion
    }
}

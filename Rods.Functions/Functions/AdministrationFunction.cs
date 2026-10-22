using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Extensions.Logging;
using System.Net;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;

namespace RODS.Functions.Functions
{
    public class AdministrationFunction
    {
        private readonly ILogger<AdministrationFunction> _logger;
        private readonly AdministrationRepository _administrationRepository;

        public AdministrationFunction(ILogger<AdministrationFunction> logger, AdministrationRepository administrationRepository)
        {
            _logger = logger;
            _administrationRepository = administrationRepository;
        }

        [Function(nameof(AddYardOwner))]
        [OpenApiOperation(operationId: nameof(AddYardOwner), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(YardOwnerVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddYardOwner([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/yardOwner")] HttpRequestData req,
        [FromBody] YardOwnerVm yardOwner)
        {
            return await _administrationRepository.AddYardOwnerAsync(yardOwner);
        }

        [Function(nameof(UpdateYardOwner))]
        [OpenApiOperation(operationId: nameof(UpdateYardOwner), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(YardOwnerVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateYardOwner([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/yardOwner")] HttpRequestData req,
        [FromBody] YardOwnerVm yardOwner)
        {
            return await _administrationRepository.UpdateYardOwnerAsync(yardOwner);
        }


        [Function(nameof(AddTrackOwner))]
        [OpenApiOperation(operationId: nameof(AddTrackOwner), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrackOwnerVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddTrackOwner([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/trackOwner")] HttpRequestData req,
        [FromBody] TrackOwnerVm trackOwner)
        {
            return await _administrationRepository.AddTrackOwnerAsync(trackOwner);
        }

        [Function(nameof(UpdateTrackOwner))]
        [OpenApiOperation(operationId: nameof(UpdateTrackOwner), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrackOwnerVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateTrackOwner([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/trackOwner")] HttpRequestData req,
        [FromBody] TrackOwnerVm trackOwner)
        {
            return await _administrationRepository.UpdateTrackOwnerAsync(trackOwner);
        }


        [Function(nameof(AddRailManufacturer))]
        [OpenApiOperation(operationId: nameof(AddRailManufacturer), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RailManufacturerVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddRailManufacturer([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/railManufacturer")] HttpRequestData req,
        [FromBody] RailManufacturerVm railManufacturer)
        {
            return await _administrationRepository.AddRailManufacturerAsync(railManufacturer);
        }

        [Function(nameof(UpdateRailManufacturer))]
        [OpenApiOperation(operationId: nameof(UpdateRailManufacturer), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RailManufacturerVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateRailManufacturer([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/railManufacturer")] HttpRequestData req,
        [FromBody] RailManufacturerVm railManufacturer)
        {
            return await _administrationRepository.UpdateRailManufacturerAsync(railManufacturer);
        }

        [Function(nameof(AddTrainOperator))]
        [OpenApiOperation(operationId: nameof(AddTrainOperator), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrainOperatorVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddTrainOperator([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/trainOperator")] HttpRequestData req,
        [FromBody] TrainOperatorVm trainOperator)
        {
            return await _administrationRepository.AddTrainOperatorAsync(trainOperator);
        }

        [Function(nameof(UpdateTrainOperator))]
        [OpenApiOperation(operationId: nameof(UpdateTrainOperator), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrainOperatorVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateTrainOperator([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/trainOperator")] HttpRequestData req,
        [FromBody] TrainOperatorVm trainOperator)
        {
            return await _administrationRepository.UpdateTrainOperatorAsync(trainOperator);
        }

        [Function(nameof(AddComponentManufacturer))]
        [OpenApiOperation(operationId: nameof(AddComponentManufacturer), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ComponentManufacturerVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddComponentManufacturer([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/componentManufacturer")] HttpRequestData req,
        [FromBody] ComponentManufacturerVm componentManufacturer)
        {
            return await _administrationRepository.AddComponentManufacturerAsync(componentManufacturer);
        }

        [Function(nameof(UpdateComponentManufacturer))]
        [OpenApiOperation(operationId: nameof(UpdateComponentManufacturer), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ComponentManufacturerVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateComponentManufacturer([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/componentManufacturer")] HttpRequestData req,
        [FromBody] ComponentManufacturerVm componentManufacturer)
        {
            return await _administrationRepository.UpdateComponentManufacturerAsync(componentManufacturer);
        }

        [Function(nameof(AddLabName))]
        [OpenApiOperation(operationId: nameof(AddLabName), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(LabNameVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddLabName([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/labName")] HttpRequestData req,
        [FromBody] LabNameVm labName)
        {
            return await _administrationRepository.AddLabNameAsync(labName);
        }

        [Function(nameof(UpdateLabName))]
        [OpenApiOperation(operationId: nameof(UpdateLabName), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(LabNameVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateLabName([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/labName")] HttpRequestData req,
        [FromBody] LabNameVm labName)
        {
            return await _administrationRepository.UpdateLabNameAsync(labName);
        }

        [Function(nameof(AddReportedBy))]
        [OpenApiOperation(operationId: nameof(AddReportedBy), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ReportedByVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddReportedBy([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/reportedBy")] HttpRequestData req,
        [FromBody] ReportedByVm reportedBy)
        {
            return await _administrationRepository.AddReportedByAsync(reportedBy);
        }

        [Function(nameof(UpdateReportedBy))]
        [OpenApiOperation(operationId: nameof(UpdateReportedBy), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ReportedByVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateReportedBy([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/reportedBy")] HttpRequestData req,
        [FromBody] ReportedByVm reportedBy)
        {
            return await _administrationRepository.UpdateReportedByAsync(reportedBy);
        }

        [Function(nameof(AddReportingCo))]
        [OpenApiOperation(operationId: nameof(AddReportingCo), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ReportingCoVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddReportingCo([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/reportingCo")] HttpRequestData req,
        [FromBody] ReportingCoVm reportingCo)
        {
            return await _administrationRepository.AddReportingCoAsync(reportingCo);
        }

        [Function(nameof(UpdateReportingCo))]
        [OpenApiOperation(operationId: nameof(UpdateReportingCo), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ReportingCoVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateReportingCo([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/reportingCo")] HttpRequestData req,
        [FromBody] ReportingCoVm reportingCo)
        {
            return await _administrationRepository.UpdateReportingCoAsync(reportingCo);
        }

        [Function(nameof(AddTrainControl))]
        [OpenApiOperation(operationId: nameof(AddTrainControl), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrainControlVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddTrainControl([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/trainControl")] HttpRequestData req,
        [FromBody] TrainControlVm trainControl)
        {
            return await _administrationRepository.AddTrainControlAsync(trainControl);
        }

        [Function(nameof(UpdateTrainControl))]
        [OpenApiOperation(operationId: nameof(UpdateTrainControl), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(TrainControlVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateTrainControl([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/trainControl")] HttpRequestData req,
        [FromBody] TrainControlVm trainControl)
        {
            return await _administrationRepository.UpdateTrainControlAsync(trainControl);
        }

        [Function(nameof(AddVehicleType))]
        [OpenApiOperation(operationId: nameof(AddVehicleType), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(VehicleTypeVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddVehicleType([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/vehicleType")] HttpRequestData req,
        [FromBody] VehicleTypeVm vehicleType)
        {
            return await _administrationRepository.AddVehicleTypeAsync(vehicleType);
        }

        [Function(nameof(UpdateVehicleType))]
        [OpenApiOperation(operationId: nameof(UpdateVehicleType), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(VehicleTypeVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateVehicleType([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/vehicleType")] HttpRequestData req,
        [FromBody] VehicleTypeVm vehicleType)
        {
            return await _administrationRepository.UpdateVehicleTypeAsync(vehicleType);
        }

        [Function(nameof(AddProvince))]
        [OpenApiOperation(operationId: nameof(AddProvince), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ProvinceVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddProvince([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/province")] HttpRequestData req,
        [FromBody] ProvinceVm province)
        {
            return await _administrationRepository.AddProvinceAsync(province);
        }

        [Function(nameof(UpdateProvince))]
        [OpenApiOperation(operationId: nameof(UpdateProvince), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ProvinceVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateProvince([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/province")] HttpRequestData req,
        [FromBody] ProvinceVm province)
        {
            return await _administrationRepository.UpdateProvinceAsync(province);
        }

        [Function(nameof(AddYardName))]
        [OpenApiOperation(operationId: nameof(AddYardName), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(YardNameVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddYardName([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/yardName")] HttpRequestData req,
        [FromBody] YardNameVm yardName)
        {
            return await _administrationRepository.AddYardNameAsync(yardName);
        }

        [Function(nameof(UpdateYardName))]
        [OpenApiOperation(operationId: nameof(UpdateYardName), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(YardNameVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateYardName([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/yardName")] HttpRequestData req,
        [FromBody] YardNameVm yardName)
        {
            return await _administrationRepository.UpdateYardNameAsync(yardName);
        }

        [Function(nameof(AddCityTown))]
        [OpenApiOperation(operationId: nameof(AddCityTown), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(CityTownVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddCityTown([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/cityTown")] HttpRequestData req,
        [FromBody] CityTownVm cityTown)
        {
            return await _administrationRepository.AddCityTownAsync(cityTown);
        }

        [Function(nameof(UpdateCityTown))]
        [OpenApiOperation(operationId: nameof(UpdateCityTown), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(CityTownVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateCityTown([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/cityTown")] HttpRequestData req,
        [FromBody] CityTownVm cityTown)
        {
            return await _administrationRepository.UpdateCityTownAsync(cityTown);
        }

        [Function(nameof(AddPartName))]
        [OpenApiOperation(operationId: nameof(AddPartName), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(PartNameVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddPartName([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/partName")] HttpRequestData req,
        [FromBody] PartNameVm partName)
        {
            return await _administrationRepository.AddPartNameAsync(partName);
        }

        [Function(nameof(UpdatePartName))]
        [OpenApiOperation(operationId: nameof(UpdatePartName), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(PartNameVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdatePartName([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/partName")] HttpRequestData req,
        [FromBody] PartNameVm partName)
        {
            return await _administrationRepository.UpdatePartNameAsync(partName);
        }

        [Function(nameof(AddProductType))]
        [OpenApiOperation(operationId: nameof(AddProductType), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ProductTypeVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddProductType([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/productType")] HttpRequestData req,
        [FromBody] ProductTypeVm productType)
        {
            return await _administrationRepository.AddProductTypeAsync(productType);
        }

        [Function(nameof(UpdateProductType))]
        [OpenApiOperation(operationId: nameof(UpdateProductType), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(ProductTypeVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateProductType([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/productType")] HttpRequestData req,
        [FromBody] ProductTypeVm productType)
        {
            return await _administrationRepository.UpdateProductTypeAsync(productType);
        }

        [Function(nameof(AddRSType))]
        [OpenApiOperation(operationId: nameof(AddRSType), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RsTypeVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddRSType([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/rsType")] HttpRequestData req,
        [FromBody] RsTypeVm rsType)
        {
            return await _administrationRepository.AddRSTypeAsync(rsType);
        }

        [Function(nameof(UpdateRSType))]
        [OpenApiOperation(operationId: nameof(UpdateRSType), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RsTypeVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateRSType([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/rsType")] HttpRequestData req,
        [FromBody] RsTypeVm rsType)
        {
            return await _administrationRepository.UpdateRSTypeAsync(rsType);
        }

        [Function(nameof(AddStation))]
        [OpenApiOperation(operationId: nameof(AddStation), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(StationVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddStation([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/station")] HttpRequestData req,
        [FromBody] StationVm station)
        {
            return await _administrationRepository.AddStationAsync(station);
        }

        [Function(nameof(UpdateStation))]
        [OpenApiOperation(operationId: nameof(UpdateStation), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(StationVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateStation([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/station")] HttpRequestData req,
        [FromBody] StationVm station)
        {
            return await _administrationRepository.UpdateStationAsync(station);
        }

        [Function(nameof(AddSubdName))]
        [OpenApiOperation(operationId: nameof(AddSubdName), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(SubdNameVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddSubdName([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/subdName")] HttpRequestData req,
        [FromBody] SubdNameVm subdName)
        {
            return await _administrationRepository.AddSubdNameAsync(subdName);
        }

        [Function(nameof(UpdateSubdName))]
        [OpenApiOperation(operationId: nameof(UpdateSubdName), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(SubdNameVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateSubdName([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/subdName")] HttpRequestData req,
        [FromBody] SubdNameVm subdName)
        {
            return await _administrationRepository.UpdateSubdNameAsync(subdName);
        }

        [Function(nameof(AddSubdOwner))]
        [OpenApiOperation(operationId: nameof(AddSubdOwner), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(SubdOwnerVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> AddSubdOwner([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v2/administration/subdOwner")] HttpRequestData req,
        [FromBody] SubdOwnerVm subdOwner)
        {
            return await _administrationRepository.AddSubdOwnerAsync(subdOwner);
        }

        [Function(nameof(UpdateSubdOwner))]
        [OpenApiOperation(operationId: nameof(UpdateSubdOwner), tags: ["Administration"])]
        [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(SubdOwnerVm), Required = true)]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(bool))]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.InternalServerError, contentType: "application/json", bodyType: typeof(string))]
        public async Task<bool> UpdateSubdOwner([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "v2/administration/subdOwner")] HttpRequestData req,
        [FromBody] SubdOwnerVm subdOwner)
        {
            return await _administrationRepository.UpdateSubdOwnerAsync(subdOwner);
        }

    }
}

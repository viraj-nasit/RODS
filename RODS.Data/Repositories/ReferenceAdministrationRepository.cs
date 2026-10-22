using AutoMapper;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data.Core;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories
{
    public class AdministrationRepository
    {
        private readonly RodsDbContext _db;
        private readonly ILogger<AdministrationRepository> _logger;
        private readonly IMapper _mapper;

        public AdministrationRepository(RodsDbContext _dbContext, ILoggerFactory loggerFactory, IMapper mapper, TSBUser _currentUser)
        {
            _db = _dbContext;
            _logger = loggerFactory.CreateLogger<AdministrationRepository>();
            _mapper = mapper;
        }

        public async Task<bool> AddYardOwnerAsync(YardOwnerVm yardOwner)
        {
            await _db.YARD_OWNER_L.AddAsync(_mapper.Map<YARD_OWNER_L>(yardOwner));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateYardOwnerAsync(YardOwnerVm yardOwner)
        {
            YARD_OWNER_L _yardOwner = await _db.YARD_OWNER_L.FindAsync(yardOwner.YardOwnerId);

            if (_yardOwner != null)
                _db.Entry(_yardOwner).CurrentValues.SetValues(_mapper.Map<YARD_OWNER_L>(yardOwner));
            else
                await _db.YARD_OWNER_L.AddAsync(_mapper.Map<YARD_OWNER_L>(yardOwner));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddTrackOwnerAsync(TrackOwnerVm trackOwner)
        {
            await _db.TRACK_OWNER_L.AddAsync(_mapper.Map<TRACK_OWNER_L>(trackOwner));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateTrackOwnerAsync(TrackOwnerVm trackOwner)
        {
            TRACK_OWNER_L _trackOwner = await _db.TRACK_OWNER_L.FindAsync(trackOwner.TrackOwnerId);

            if (_trackOwner != null)
                _db.Entry(_trackOwner).CurrentValues.SetValues(_mapper.Map<TRACK_OWNER_L>(trackOwner));
            else
                await _db.TRACK_OWNER_L.AddAsync(_mapper.Map<TRACK_OWNER_L>(trackOwner));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddRailManufacturerAsync(RailManufacturerVm railManufacturer)
        {
            await _db.RAIL_MANUFACTURER_L.AddAsync(_mapper.Map<RAIL_MANUFACTURER_L>(railManufacturer));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateRailManufacturerAsync(RailManufacturerVm railManufacturer)
        {
            RAIL_MANUFACTURER_L _railManufacturer = await _db.RAIL_MANUFACTURER_L.FindAsync(railManufacturer.RailManufacturerId);

            if (_railManufacturer != null)
                _db.Entry(_railManufacturer).CurrentValues.SetValues(_mapper.Map<RAIL_MANUFACTURER_L>(railManufacturer));
            else
                await _db.RAIL_MANUFACTURER_L.AddAsync(_mapper.Map<RAIL_MANUFACTURER_L>(railManufacturer));

            return await _db.SaveChangesAsync() != 0;
        }


        public async Task<bool> AddTrainOperatorAsync(TrainOperatorVm trainOperator)
        {
            await _db.TRAIN_OPERATOR_L.AddAsync(_mapper.Map<TRAIN_OPERATOR_L>(trainOperator));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateTrainOperatorAsync(TrainOperatorVm trainOperator)
        {
            TRAIN_OPERATOR_L _trainOperator = await _db.TRAIN_OPERATOR_L.FindAsync(trainOperator.TrainOperatorId);

            if (_trainOperator != null)
                _db.Entry(_trainOperator).CurrentValues.SetValues(_mapper.Map<TRAIN_OPERATOR_L>(trainOperator));
            else
                await _db.TRAIN_OPERATOR_L.AddAsync(_mapper.Map<TRAIN_OPERATOR_L>(trainOperator));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddComponentManufacturerAsync(ComponentManufacturerVm componentManufacturer)
        {
            await _db.COMPONENT_MANUFACTURER_L.AddAsync(_mapper.Map<COMPONENT_MANUFACTURER_L>(componentManufacturer));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateComponentManufacturerAsync(ComponentManufacturerVm componentManufacturer)
        {
            COMPONENT_MANUFACTURER_L _componentManufacturer = await _db.COMPONENT_MANUFACTURER_L.FindAsync(componentManufacturer.ComponentManufacturerId);

            if (_componentManufacturer != null)
                _db.Entry(_componentManufacturer).CurrentValues.SetValues(_mapper.Map<COMPONENT_MANUFACTURER_L>(componentManufacturer));
            else
                await _db.COMPONENT_MANUFACTURER_L.AddAsync(_mapper.Map<COMPONENT_MANUFACTURER_L>(componentManufacturer));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddLabNameAsync(LabNameVm labName)
        {
            await _db.LAB_NAME_L.AddAsync(_mapper.Map<LAB_NAME_L>(labName));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateLabNameAsync(LabNameVm labName)
        {
            LAB_NAME_L _labName = await _db.LAB_NAME_L.FindAsync(labName.LabNameId);

            if (_labName != null)
                _db.Entry(_labName).CurrentValues.SetValues(_mapper.Map<LAB_NAME_L>(labName));
            else
                await _db.LAB_NAME_L.AddAsync(_mapper.Map<LAB_NAME_L>(labName));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddReportedByAsync(ReportedByVm reportedBy)
        {
            await _db.REPORTED_BY_L.AddAsync(_mapper.Map<REPORTED_BY_L>(reportedBy));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateReportedByAsync(ReportedByVm reportedBy)
        {
            REPORTED_BY_L _reportedBy = await _db.REPORTED_BY_L.FindAsync(reportedBy.ReportedById);

            if (_reportedBy != null)
                _db.Entry(_reportedBy).CurrentValues.SetValues(_mapper.Map<REPORTED_BY_L>(reportedBy));
            else
                await _db.REPORTED_BY_L.AddAsync(_mapper.Map<REPORTED_BY_L>(reportedBy));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddReportingCoAsync(ReportingCoVm reportingCo)
        {
            await _db.REPORTING_CO_L.AddAsync(_mapper.Map<REPORTING_CO_L>(reportingCo));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateReportingCoAsync(ReportingCoVm reportingCo)
        {
            REPORTING_CO_L _reportingCo = await _db.REPORTING_CO_L.FindAsync(reportingCo.ReportingCoId);

            if (_reportingCo != null)
                _db.Entry(_reportingCo).CurrentValues.SetValues(_mapper.Map<REPORTING_CO_L>(reportingCo));
            else
                await _db.REPORTING_CO_L.AddAsync(_mapper.Map<REPORTING_CO_L>(reportingCo));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddTrainControlAsync(TrainControlVm trainControl)
        {
            await _db.TRAIN_CONTROL_L.AddAsync(_mapper.Map<TRAIN_CONTROL_L>(trainControl));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateTrainControlAsync(TrainControlVm trainControl)
        {
            TRAIN_CONTROL_L _trainControl = await _db.TRAIN_CONTROL_L.FindAsync(trainControl.TrainControlId);

            if (_trainControl != null)
                _db.Entry(_trainControl).CurrentValues.SetValues(_mapper.Map<TRAIN_CONTROL_L>(trainControl));
            else
                await _db.TRAIN_CONTROL_L.AddAsync(_mapper.Map<TRAIN_CONTROL_L>(trainControl));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddVehicleTypeAsync(VehicleTypeVm vehicleType)
        {
            await _db.VEHICLE_TYPE_L.AddAsync(_mapper.Map<VEHICLE_TYPE_L>(vehicleType));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateVehicleTypeAsync(VehicleTypeVm vehicleType)
        {
            VEHICLE_TYPE_L _vehicleType = await _db.VEHICLE_TYPE_L.FindAsync(vehicleType.VehicleTypeId);

            if (_vehicleType != null)
                _db.Entry(_vehicleType).CurrentValues.SetValues(_mapper.Map<VEHICLE_TYPE_L>(vehicleType));
            else
                await _db.VEHICLE_TYPE_L.AddAsync(_mapper.Map<VEHICLE_TYPE_L>(vehicleType));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddProvinceAsync(ProvinceVm province)
        {
            await _db.PROVINCE_L.AddAsync(_mapper.Map<PROVINCE_L>(province));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateProvinceAsync(ProvinceVm province)
        {
            PROVINCE_L _province = await _db.PROVINCE_L.FindAsync(province.ProvinceId);

            if (_province != null)
                _db.Entry(_province).CurrentValues.SetValues(_mapper.Map<PROVINCE_L>(province));
            else
                await _db.PROVINCE_L.AddAsync(_mapper.Map<PROVINCE_L>(province));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddYardNameAsync(YardNameVm yardName)
        {
            await _db.YARD_NAME_L.AddAsync(_mapper.Map<YARD_NAME_L>(yardName));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateYardNameAsync(YardNameVm yardName)
        {
            YARD_NAME_L _yardName = await _db.YARD_NAME_L.FindAsync(yardName.YardNameId);

            if (_yardName != null)
                _db.Entry(_yardName).CurrentValues.SetValues(_mapper.Map<YARD_NAME_L>(yardName));
            else
                await _db.YARD_NAME_L.AddAsync(_mapper.Map<YARD_NAME_L>(yardName));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddCityTownAsync(CityTownVm cityTown)
        {
            await _db.CITY_TOWN_L.AddAsync(_mapper.Map<CITY_TOWN_L>(cityTown));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateCityTownAsync(CityTownVm cityTown)
        {
            CITY_TOWN_L _cityTown = await _db.CITY_TOWN_L.FindAsync(cityTown.CityTownId);

            if (_cityTown != null)
                _db.Entry(_cityTown).CurrentValues.SetValues(_mapper.Map<CITY_TOWN_L>(cityTown));
            else
                await _db.CITY_TOWN_L.AddAsync(_mapper.Map<CITY_TOWN_L>(cityTown));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddPartNameAsync(PartNameVm partName)
        {
            await _db.PART_NAME_L.AddAsync(_mapper.Map<PART_NAME_L>(partName));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdatePartNameAsync(PartNameVm partName)
        {
            PART_NAME_L _partName = await _db.PART_NAME_L.FindAsync(partName.PartNameId);

            if (_partName != null)
                _db.Entry(_partName).CurrentValues.SetValues(_mapper.Map<PART_NAME_L>(partName));
            else
                await _db.PART_NAME_L.AddAsync(_mapper.Map<PART_NAME_L>(partName));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddProductTypeAsync(ProductTypeVm productType)
        {
            await _db.PRODUCT_TYPE_L.AddAsync(_mapper.Map<PRODUCT_TYPE_L>(productType));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateProductTypeAsync(ProductTypeVm productType)
        {
            PRODUCT_TYPE_L _productType = await _db.PRODUCT_TYPE_L.FindAsync(productType.ProductTypeId);

            if (_productType != null)
                _db.Entry(_productType).CurrentValues.SetValues(_mapper.Map<PRODUCT_TYPE_L>(productType));
            else
                await _db.PRODUCT_TYPE_L.AddAsync(_mapper.Map<PRODUCT_TYPE_L>(productType));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddRSTypeAsync(RsTypeVm rsType)
        {
            await _db.RS_TYPE_L.AddAsync(_mapper.Map<RS_TYPE_L>(rsType));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateRSTypeAsync(RsTypeVm rsType)
        {
            RS_TYPE_L _rsType = await _db.RS_TYPE_L.FindAsync(rsType.RsTypeId);

            if (_rsType != null)
                _db.Entry(_rsType).CurrentValues.SetValues(_mapper.Map<RS_TYPE_L>(rsType));
            else
                await _db.RS_TYPE_L.AddAsync(_mapper.Map<RS_TYPE_L>(rsType));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddStationAsync(StationVm station)
        {
            await _db.STATION_L.AddAsync(_mapper.Map<STATION_L>(station));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateStationAsync(StationVm station)
        {
            STATION_L _station = await _db.STATION_L.FindAsync(station.StationId);

            if (_station != null)
                _db.Entry(_station).CurrentValues.SetValues(_mapper.Map<STATION_L>(station));
            else
                await _db.STATION_L.AddAsync(_mapper.Map<STATION_L>(station));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddSubdNameAsync(SubdNameVm subdName)
        {
            await _db.SUBD_NAME_L.AddAsync(_mapper.Map<SUBD_NAME_L>(subdName));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateSubdNameAsync(SubdNameVm subdName)
        {
            SUBD_NAME_L _station = await _db.SUBD_NAME_L.FindAsync(subdName.SubdNameId);

            if (_station != null)
                _db.Entry(_station).CurrentValues.SetValues(_mapper.Map<SUBD_NAME_L>(subdName));
            else
                await _db.SUBD_NAME_L.AddAsync(_mapper.Map<SUBD_NAME_L>(subdName));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> AddSubdOwnerAsync(SubdOwnerVm subdOwner)
        {
            await _db.SUBD_OWNER_L.AddAsync(_mapper.Map<SUBD_OWNER_L>(subdOwner));
            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateSubdOwnerAsync(SubdOwnerVm subdOwner)
        {
            SUBD_OWNER_L existingSubdOwner = await _db.SUBD_OWNER_L.FindAsync(subdOwner.SubdOwnerId);

            if (existingSubdOwner != null)
                _db.Entry(existingSubdOwner).CurrentValues.SetValues(_mapper.Map<SUBD_OWNER_L>(subdOwner));
            else
                await _db.SUBD_OWNER_L.AddAsync(_mapper.Map<SUBD_OWNER_L>(subdOwner));

            return await _db.SaveChangesAsync() != 0;
        }

    }
}

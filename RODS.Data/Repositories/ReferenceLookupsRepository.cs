using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using static TSB.RODS.Data.Enumerations.Enums;

namespace TSB.RODS.Data.Repositories
{
    public class LookupsRepository
    {
        private RodsDbContext _db;
        private IMapper _mapper;

        public LookupsRepository(RodsDbContext dbContextContext, IMapper mapper)
        {
            _db = dbContextContext;
            _mapper = mapper;
        }

        public async Task<List<AccIncTypeVm>> GetAccIncTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<AccIncTypeVm>>(await GetFilteredAndOrderedListAsync(_db.ACC_INC_TYPE_L, lang, filter));

        public async Task<List<ActivityTypeVm>> GetActivityTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<ActivityTypeVm>>(await GetFilteredAndOrderedListAsync(_db.ACTIVITY_TYPE_L, lang, filter));

        public async Task<List<AdjLandTypeVm>> GetAdjLandTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<AdjLandTypeVm>>(await GetFilteredAndOrderedListAsync(_db.ADJ_LAND_TYPE_L, lang, filter));

        public async Task<List<AgencyNotifiedVm>> GetAgencyNotifiedAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<AgencyNotifiedVm>>(await GetFilteredAndOrderedListAsync(_db.AGENCY_NOTIFIED_L, lang, filter));

        public async Task<List<AwdFeatureVm>> GetAwdFeatureAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<AwdFeatureVm>>(await GetFilteredAndOrderedListAsync(_db.AWD_FEATURE_L, lang, filter));


        public async Task<List<AwdTypeVm>> GetAwdTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<AwdTypeVm>>(await GetFilteredAndOrderedListAsync(_db.AWD_TYPE_L, lang, filter));

        public async Task<List<BallastTypeVm>> GetBallastTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<BallastTypeVm>>(await GetFilteredAndOrderedListAsync(_db.BALLAST_TYPE_L, lang, filter));

        public async Task<List<BrakeBeamTypeVm>> GetBrakeBeamTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<BrakeBeamTypeVm>>(await GetFilteredAndOrderedListAsync(_db.BRAKE_BEAM_TYPE_L, lang, filter));

        public async Task<List<BrakeTestTypeVm>> GetBrakeTestTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<BrakeTestTypeVm>>(await GetFilteredAndOrderedListAsync(_db.BRAKE_TEST_TYPE_L, lang, filter));

        public async Task<List<CarLoadStatusVm>> GetCarLoadStatusAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<CarLoadStatusVm>>(await GetFilteredAndOrderedListAsync(_db.CAR_LOAD_STATUS_L, lang, filter));

        public async Task<List<CauseCodeVm>> GetCauseCodeByParentAsync(int? parentCauseCode, CancellationToken cancellationToken = default)
        {
            List<CAUSE_CODE_L> result;
            if (parentCauseCode.HasValue)
                result = await _db.CAUSE_CODE_L.Where(c => c.CAUSE_CODE_PARENT_ID == parentCauseCode).ToListAsync(cancellationToken);
            else
                result = await _db.CAUSE_CODE_L.ToListAsync(cancellationToken);

            return _mapper.Map<List<CauseCodeVm>>(result);
        }

        public async Task<CauseCodeVm> GetCauseByCauseCodeAsync(int causeCodeId) =>
            _mapper.Map<CauseCodeVm>(await _db.CAUSE_CODE_L.FindAsync(causeCodeId));

        public async Task<List<CityTownVm>> GetCityTownAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly)
        {
            _ = lang;
            IQueryable<CITY_TOWN_L> query = filter switch
            {
                LookupStatusFilter.ActiveOnly => _db.CITY_TOWN_L.Where(town => town.STATUS == 0),
                LookupStatusFilter.InactiveOnly => _db.CITY_TOWN_L.Where(town => town.STATUS == 1),
                _ => _db.CITY_TOWN_L,
            };

            return _mapper.Map<List<CityTownVm>>(await query.OrderBy(town => town.CITY_TOWN_NAME).ToListAsync());
        }

        public async Task<List<ClassVm>> GetClassAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<ClassVm>>(await GetFilteredAndOrderedListAsync(_db.CLASS_L, lang, filter));

        public async Task<List<CollisionTypeVm>> GetCollisionTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<CollisionTypeVm>>(await GetFilteredAndOrderedListAsync(_db.COLLISION_TYPE_L, lang, filter));

        public async Task<List<ComponentManufacturerVm>> GetComponentManufacturerAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<ComponentManufacturerVm>>(await GetFilteredAndOrderedListAsync(_db.COMPONENT_MANUFACTURER_L, lang, filter));

        public async Task<List<ConstructionMaterialVm>> GetConstructionMaterialAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<ConstructionMaterialVm>>(await GetFilteredAndOrderedListAsync(_db.CONSTRUCTION_MATERIAL_L, lang, filter));

        public async Task<List<CouplerTypeVm>> GetCouplerTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<CouplerTypeVm>>(await GetFilteredAndOrderedListAsync(_db.COUPLER_TYPE_L, lang, filter));

        public async Task<List<CrewTypeVm>> GetCrewTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<CrewTypeVm>>(await GetFilteredAndOrderedListAsync(_db.CREW_TYPE_L, lang, filter));

        public async Task<List<CurvatureDirVm>> GetCurvatureDirAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<CurvatureDirVm>>(await GetFilteredAndOrderedListAsync(_db.CURVATURE_DIR_L, lang, filter));

        public async Task<List<CurvatureVm>> GetCurvatureAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<CurvatureVm>>(await GetFilteredAndOrderedListAsync(_db.CURVATURE_L, lang, filter));

        public async Task<List<DamageLevelVm>> GetDamageLevelAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DamageLevelVm>>(await GetFilteredAndOrderedListAsync(_db.DAMAGE_LEVEL_L, lang, filter));

        public async Task<List<DamageLocationVm>> GetDamageLocationAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DamageLocationVm>>(await GetFilteredAndOrderedListAsync(_db.DAMAGE_LOCATION_L, lang, filter));

        public async Task<List<DgMovementAuthorityVm>> GetDgMovementAuthorityAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DgMovementAuthorityVm>>(await GetFilteredAndOrderedListAsync(_db.DG_MOVEMENT_AUTHORITY_L, lang, filter));

        public async Task<List<DgReleaseLocationVm>> GetDgReleaseLocationAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DgReleaseLocationVm>>(await GetFilteredAndOrderedListAsync(_db.DG_RELEASE_LOCATION_L, lang, filter));

        public async Task<List<DirectionVm>> GetDirectionAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DirectionVm>>(await GetFilteredAndOrderedListAsync(_db.DIRECTION_L, lang, filter));

        public async Task<List<DiscoveredByVm>> GetDiscoveredByAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DiscoveredByVm>>(await GetFilteredAndOrderedListAsync(_db.DISCOVERED_BY_L, lang, filter));

        public async Task<List<DitchlightVm>> GetDitchlightAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DitchlightVm>>(await GetFilteredAndOrderedListAsync(_db.DITCHLIGHT_L, lang, filter));

        public async Task<List<DraftGearTypeVm>> GetDraftGearTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DraftGearTypeVm>>(await GetFilteredAndOrderedListAsync(_db.DRAFT_GEAR_TYPE_L, lang, filter));

        public async Task<List<DraftLocationVm>> GetDraftLocationAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DraftLocationVm>>(await GetFilteredAndOrderedListAsync(_db.DRAFT_LOCATION_L, lang, filter));

        public async Task<List<DriverActionVm>> GetDriverActionAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DriverActionVm>>(await GetFilteredAndOrderedListAsync(_db.DRIVER_ACTION_L, lang, filter));

        public async Task<List<DriverVisibilityTypeVm>> GetDriverVisibilityTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DriverVisibilityTypeVm>>(await GetFilteredAndOrderedListAsync(_db.DRIVER_VISIBILITY_TYPE_L, lang, filter));

        public async Task<List<DutyCallVm>> GetDutyCallAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<DutyCallVm>>(await GetFilteredAndOrderedListAsync(_db.DUTY_CALL_L, lang, filter));

        public async Task<List<EaseOfEgressVm>> GetEaseOfEgressAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<EaseOfEgressVm>>(await GetFilteredAndOrderedListAsync(_db.EASE_OF_EGRESS_L, lang, filter));

        public async Task<List<EgressDifficultVm>> GetEgressDifficultAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<EgressDifficultVm>>(await GetFilteredAndOrderedListAsync(_db.EGRESS_DIFFICULT_L, lang, filter));

        public async Task<List<EgressRouteTypeVm>> GetEgressRouteTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<EgressRouteTypeVm>>(await GetFilteredAndOrderedListAsync(_db.EGRESS_ROUTE_TYPE_L, lang, filter));

        public async Task<List<EmergencyEquipmentVm>> GetEmergencyEquipmentAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<EmergencyEquipmentVm>>(await GetFilteredAndOrderedListAsync(_db.EMERGENCY_EQUIPMENT_L, lang, filter));

        public async Task<List<EvacAgencyVm>> GetEvacAgencyAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<EvacAgencyVm>>(await GetFilteredAndOrderedListAsync(_db.EVAC_AGENCY_L, lang, filter));

        public async Task<List<EntryPointVm>> GetEntryPointAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<EntryPointVm>>(await GetFilteredAndOrderedListAsync(_db.ENTRY_POINT_L, lang, filter));

        public async Task<List<FenceConditionVm>> GetFenceConditionAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<FenceConditionVm>>(await GetFilteredAndOrderedListAsync(_db.FENCE_CONDITION_L, lang, filter));

        public async Task<List<FrogTypeVm>> GetFrogTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<FrogTypeVm>>(await GetFilteredAndOrderedListAsync(_db.FROG_TYPE_L, lang, filter));

        public async Task<List<FuelLostTypeVm>> GetFuelLostTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<FuelLostTypeVm>>(await GetFilteredAndOrderedListAsync(_db.FUEL_LOST_TYPE_L, lang, filter));

        public async Task<List<GenderVm>> GetGenderAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<GenderVm>>(await GetFilteredAndOrderedListAsync(_db.GENDER_L, lang, filter));

        public async Task<List<GroundConditionTypeVm>> GetGroundConditionTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<GroundConditionTypeVm>>(await GetFilteredAndOrderedListAsync(_db.GROUND_CONDITION_TYPE_L, lang, filter));

        public async Task<List<HandbrakeTypeVm>> GetHandbrakeTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<HandbrakeTypeVm>>(await GetFilteredAndOrderedListAsync(_db.HANDBRAKE_TYPE_L, lang, filter));

        public async Task<List<HeadlightVm>> GetHeadlightAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<HeadlightVm>>(await GetFilteredAndOrderedListAsync(_db.HEADLIGHT_L, lang, filter));

        public async Task<List<HwySignTypeVm>> GetHwySignTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<HwySignTypeVm>>(await GetFilteredAndOrderedListAsync(_db.HWY_SIGN_TYPE_L, lang, filter));

        public async Task<List<IndividualRoleVm>> GetIndividualRoleAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<IndividualRoleVm>>(await GetFilteredAndOrderedListAsync(_db.INDIVIDUAL_ROLE_L, lang, filter));

        public async Task<List<JournalSizeVm>> GetJournalSizeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<JournalSizeVm>>(await GetFilteredAndOrderedListAsync(_db.JOURNAL_SIZE_L, lang, filter));

        public async Task<List<LabNameVm>> GetLabNameAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<LabNameVm>>(await GetFilteredAndOrderedListAsync(_db.LAB_NAME_L, lang, filter));

        public async Task<List<LanguageVm>> GetLanguageAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<LanguageVm>>(await GetFilteredAndOrderedListAsync(_db.LANGUAGE_L, lang, filter));

        public async Task<List<LightConditionVm>> GetLightConditionAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<LightConditionVm>>(await GetFilteredAndOrderedListAsync(_db.LIGHT_CONDITION_L, lang, filter));

        public async Task<List<LocationVm>> GetLocationAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<LocationVm>>(await GetFilteredAndOrderedListAsync(_db.LOCATION_L, lang, filter));

        public async Task<List<MainTrackAuthorizationVm>> GetMainTrackAuthorizationAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<MainTrackAuthorizationVm>>(await GetFilteredAndOrderedListAsync(_db.MAIN_TRACK_AUTHORIZATION_L, lang, filter));

        public async Task<List<MedicalConditionVm>> GetMedicalConditionAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<MedicalConditionVm>>(await GetFilteredAndOrderedListAsync(_db.MEDICAL_CONDITION_L, lang, filter));

        public async Task<List<MetallurgyVm>> GetMetallurgyAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<MetallurgyVm>>(await GetFilteredAndOrderedListAsync(_db.METALLURGY_L, lang, filter));

        public async Task<List<MotivePowerControlVm>> GetMotivePowerControlAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<MotivePowerControlVm>>(await GetFilteredAndOrderedListAsync(_db.MOTIVE_POWER_CONTROL_L, lang, filter));

        public async Task<List<MovementControlTypeVm>> GetMovementControlTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<MovementControlTypeVm>>(await GetFilteredAndOrderedListAsync(_db.MOVEMENT_CONTROL_TYPE_L, lang, filter));

        public async Task<List<NonDgCargoVm>> GetNonDGCargoAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<NonDgCargoVm>>(await GetFilteredAndOrderedListAsync(_db.NON_DG_CARGO_L, lang, filter));

        public async Task<List<OccTypeVm>> GetOccTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<OccTypeVm>>(await GetFilteredAndOrderedListAsync(_db.OCC_TYPE_L, lang, filter));

        public async Task<List<OtherReportsReceivedVm>> GetOtherReportsReceivedAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<OtherReportsReceivedVm>>(await GetFilteredAndOrderedListAsync(_db.OTHER_REPORTS_RECEIVED_L, lang, filter));

        public async Task<List<PartNameVm>> GetPartNameAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<PartNameVm>>(await GetFilteredAndOrderedListAsync(_db.PART_NAME_L, lang, filter));

        public async Task<List<PrecipitationIntensityVm>> GetPrecipitationIntensityAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<PrecipitationIntensityVm>>(await GetFilteredAndOrderedListAsync(_db.PRECIPITATION_INTENSITY_L, lang, filter));

        public async Task<List<PrecipitationTypeVm>> GetPrecipitationTypeAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
    _mapper.Map<List<PrecipitationTypeVm>>(await GetFilteredAndOrderedListAsync(_db.PRECIPITATION_TYPE_L, lang, filter));

        public async Task<List<ProductTypeVm>> GetProductTypeAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<ProductTypeVm>>(await GetFilteredAndOrderedListAsync(_db.PRODUCT_TYPE_L, lang, filter));

        public async Task<List<PropertyTypeVm>> GetPropertyTypeAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<PropertyTypeVm>>(await GetFilteredAndOrderedListAsync(_db.PROPERTY_TYPE_L, lang, filter));

        public async Task<List<ProvinceVm>> GetProvinceAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<ProvinceVm>>(await GetFilteredAndOrderedListAsync(_db.PROVINCE_L, lang, filter));

        public async Task<List<RailInstalledVm>> GetRailInstalledAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<RailInstalledVm>>(await GetFilteredAndOrderedListAsync(_db.RAIL_INSTALLED_L, lang, filter));

        public async Task<List<RailManufacturerVm>> GetRailManufacturerAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<RailManufacturerVm>>(await GetFilteredAndOrderedListAsync(_db.RAIL_MANUFACTURER_L, lang, filter));

        public async Task<List<RailTypeVm>> GetRailTypeAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<RailTypeVm>>(await GetFilteredAndOrderedListAsync(_db.RAIL_TYPE_L, lang, filter));

        public async Task<List<RegionVm>> GetRegionAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<RegionVm>>(await GetFilteredAndOrderedListAsync(_db.REGION_L, lang, filter));

        public async Task<List<ReleaseTypeVm>> GetReleaseTypeAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<ReleaseTypeVm>>(await GetFilteredAndOrderedListAsync(_db.RELEASE_TYPE_L, lang, filter));

        public async Task<List<ReportingCoVm>> GetReportingCoAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<ReportingCoVm>>(await GetFilteredAndOrderedListAsync(_db.REPORTING_CO_L, lang, filter));

        public async Task<List<ReportedByVm>> GetReportedByAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<ReportedByVm>>(await GetFilteredAndOrderedListAsync(_db.REPORTED_BY_L, lang, filter));

        public async Task<List<RoadConditionVm>> GetRoadConditionAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<RoadConditionVm>>(await GetFilteredAndOrderedListAsync(_db.ROAD_CONDITION_L, lang, filter));

        public async Task<List<RsTypeVm>> GetRsTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<RsTypeVm>>(await GetFilteredAndOrderedListAsync(_db.RS_TYPE_L, lang, filter));

        public async Task<List<SbuTypeVm>> GetSbuTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SbuTypeVm>>(await GetFilteredAndOrderedListAsync(_db.SBU_TYPE_L, lang, filter));

        public async Task<List<ShippingTypeVm>> GetShippingTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<ShippingTypeVm>>(await GetFilteredAndOrderedListAsync(_db.SHIPPING_TYPE_L, lang, filter));

        public async Task<List<SignConditionVm>> GetSignConditionAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SignConditionVm>>(await GetFilteredAndOrderedListAsync(_db.SIGN_CONDITION_L, lang, filter));

        public async Task<List<SignalApplicationVm>> GetSignalApplicationAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SignalApplicationVm>>(await GetFilteredAndOrderedListAsync(_db.SIGNAL_APPLICATION_L, lang, filter));

        public async Task<List<SignalTypeVm>> GetSignalTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SignalTypeVm>>(await GetFilteredAndOrderedListAsync(_db.SIGNAL_TYPE_L, lang, filter));

        public async Task<List<SillTypeVm>> GetSillTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SillTypeVm>>(await GetFilteredAndOrderedListAsync(_db.SILL_TYPE_L, lang, filter));

        public async Task<List<SkyConditionVm>> GetSkyConditionAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SkyConditionVm>>(await GetFilteredAndOrderedListAsync(_db.SKY_CONDITION_L, lang, filter));

        public async Task<List<StationVm>> GetStationAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<StationVm>>(await GetFilteredAndOrderedListAsync(_db.STATION_L, lang, filter));

        public async Task<List<StationLastCertCarVm>> GetStationLastCertCarAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<StationLastCertCarVm>>(await GetFilteredAndOrderedListAsync(_db.STATION_LAST_CERT_CAR_L, lang, filter));

        public async Task<List<StatsCategoryVm>> GetStatsCategoryAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<StatsCategoryVm>>(await GetFilteredAndOrderedListAsync(_db.STATS_CATEGORY_L, lang, filter));

        public async Task<List<StructureTypeVm>> GetStructureTypeAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<StructureTypeVm>>(await GetFilteredAndOrderedListAsync(_db.STRUCTURE_TYPE_L, lang, filter));

        public async Task<List<SubdNameVm>> GetSubdNameAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SubdNameVm>>(await GetFilteredAndOrderedListAsync(_db.SUBD_NAME_L, lang, filter));

        public async Task<List<SubdNameVm>> GetSubdNameAsync(int subdOwnerId, string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SubdNameVm>>(await GetFilteredAndOrderedListAsync(_db.SUBD_NAME_L.Where(s => s.SUBD_OWNER_ID == subdOwnerId), lang, filter));

        public async Task<List<SubdOwnerVm>> GetSubdOwnerAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SubdOwnerVm>>(await GetFilteredAndOrderedListAsync(_db.SUBD_OWNER_L, lang, filter));

        public async Task<List<SubgradeTypeVm>> GetSubgradeTypeAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SubgradeTypeVm>>(await GetFilteredAndOrderedListAsync(_db.SUBGRADE_TYPE_L, lang, filter));

        public async Task<List<SwitchDirVm>> GetSwitchDirAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SwitchDirVm>>(await GetFilteredAndOrderedListAsync(_db.SWITCH_DIR_L, lang, filter));

        public async Task<List<SwitchPositionVm>> GetSwitchPositionAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<SwitchPositionVm>>(await GetFilteredAndOrderedListAsync(_db.SWITCH_POSITION_L, lang, filter));

        public async Task<List<TankSpecInitVm>> GetTankSpecInitAsync(string lang, LookupStatusFilter filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TankSpecInitVm>>(await GetFilteredAndOrderedListAsync(_db.TANK_SPEC_INIT_L, lang, filter));

        public async Task<List<TankSpecVm>> GetTankSpecAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TankSpecVm>>(await GetFilteredAndOrderedListAsync(_db.TANK_SPEC_L, lang, filter));

        public async Task<List<TibsVm>> GetTibsAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TibsVm>>(await GetFilteredAndOrderedListAsync(_db.TIBS_L, lang, filter));

        public async Task<List<TieMaterialTypeVm>> GetTieMaterialTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TieMaterialTypeVm>>(await GetFilteredAndOrderedListAsync(_db.TIE_MATERIAL_TYPE_L, lang, filter));

        public async Task<List<TimezoneVm>> GetTimezoneAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TimezoneVm>>(await GetFilteredAndOrderedListAsync(_db.TIMEZONE_L, lang, filter));

        public async Task<List<TiePlateTypeVm>> GetTiePlateTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TiePlateTypeVm>>(await GetFilteredAndOrderedListAsync(_db.TIE_PLATE_TYPE_L, lang, filter));

        public async Task<List<TopographyVm>> GetTopographyAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TopographyVm>>(await GetFilteredAndOrderedListAsync(_db.TOPOGRAPHY_L, lang, filter));

        public async Task<List<TrackFastenerTypeVm>> GetTrackFastenerTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TrackFastenerTypeVm>>(await GetFilteredAndOrderedListAsync(_db.TRACK_FASTENER_TYPE_L, lang, filter));

        public async Task<List<TrackGradientVm>> GetTrackGradientAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TrackGradientVm>>(await GetFilteredAndOrderedListAsync(_db.TRACK_GRADIENT_L, lang, filter));

        public async Task<List<TrackInspectTypeVm>> GetTrackInspectTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TrackInspectTypeVm>>(await GetFilteredAndOrderedListAsync(_db.TRACK_INSPECT_TYPE_L, lang, filter));

        public async Task<List<TrackOwnerVm>> GetTrackOwnerAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TrackOwnerVm>>(await GetFilteredAndOrderedListAsync(_db.TRACK_OWNER_L, lang, filter));

        public async Task<List<TrackTypeVm>> GetTrackTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TrackTypeVm>>(await GetFilteredAndOrderedListAsync(_db.TRACK_TYPE_L, lang, filter));

        public async Task<List<TrainControlVm>> GetTrainControlAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TrainControlVm>>(await GetFilteredAndOrderedListAsync(_db.TRAIN_CONTROL_L, lang, filter));

        public async Task<List<TrainOperatorVm>> GetTrainOperatorAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TrainOperatorVm>>(await GetFilteredAndOrderedListAsync(_db.TRAIN_OPERATOR_L, lang, filter));

        public async Task<List<TrainTypeVm>> GetTrainTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TrainTypeVm>>(await GetFilteredAndOrderedListAsync(_db.TRAIN_TYPE_L, lang, filter));

        public async Task<List<TrainVisibilityTypeVm>> GetTrainVisibilityTypeAsync(string lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TrainVisibilityTypeVm>>(await GetFilteredAndOrderedListAsync(_db.TRAIN_VISIBILITY_TYPE_L, lang, filter));

        public async Task<List<TurnoutDirVm>> GetTurnoutDirAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TurnoutDirVm>>(await GetFilteredAndOrderedListAsync(_db.TURNOUT_DIR_L, lang, filter));

        public async Task<List<TurnoutSwitchTypeVm>> GetTurnoutSwitchTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<TurnoutSwitchTypeVm>>(await GetFilteredAndOrderedListAsync(_db.TURNOUT_SWITCH_TYPE_L, lang, filter));

        public async Task<List<VehicleTypeVm>> GetVehicleTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<VehicleTypeVm>>(await GetFilteredAndOrderedListAsync(_db.VEHICLE_TYPE_L, lang, filter));

        public async Task<List<WaysideInstallTypeVm>> GetWaysideInstallTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<WaysideInstallTypeVm>>(await GetFilteredAndOrderedListAsync(_db.WAYSIDE_INSTALL_TYPE_L, lang, filter));

        public async Task<List<WeatherSourceVm>> GetWeatherSourceAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<WeatherSourceVm>>(await GetFilteredAndOrderedListAsync(_db.WEATHER_SOURCE_L, lang, filter));

        public async Task<List<WheelClassVm>> GetWheelClassAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<WheelClassVm>>(await GetFilteredAndOrderedListAsync(_db.WHEEL_CLASS_L, lang, filter));

        public async Task<List<WheelDiameterVm>> GetWheelDiameterAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<WheelDiameterVm>>(await GetFilteredAndOrderedListAsync(_db.WHEEL_DIAMETER_L, lang, filter));

        public async Task<List<WheelTypeVm>> GetWheelTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<WheelTypeVm>>(await GetFilteredAndOrderedListAsync(_db.WHEEL_TYPE_L, lang, filter));

        public async Task<List<WindVm>> GetWindAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<WindVm>>(await GetFilteredAndOrderedListAsync(_db.WIND_L, lang, filter));

        public async Task<List<XingImpactTypeVm>> GetXingImpactTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<XingImpactTypeVm>>(await GetFilteredAndOrderedListAsync(_db.XING_IMPACT_TYPE_L, lang, filter));

        public async Task<List<XingLocationVm>> GetXingLocationAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<XingLocationVm>>(await GetFilteredAndOrderedListAsync(_db.XING_LOCATION_L, lang, filter));

        public async Task<List<XingRoadApproachVm>> GetXingRoadApproachAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<XingRoadApproachVm>>(await GetFilteredAndOrderedListAsync(_db.XING_ROAD_APPROACH_L, lang, filter));

        public async Task<List<YardTypeVm>> GetYardTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<YardTypeVm>>(await GetFilteredAndOrderedListAsync(_db.YARD_TYPE_L, lang, filter));

        public async Task<List<XingSightlineVm>> GetXingSightlineAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<XingSightlineVm>>(await GetFilteredAndOrderedListAsync(_db.XING_SIGHTLINE_L, lang, filter));

        public async Task<List<XingTypeVm>> GetXingTypeAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<XingTypeVm>>(await GetFilteredAndOrderedListAsync(_db.XING_TYPE_L, lang, filter));

        public async Task<List<YardNameVm>> GetYardNameAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<YardNameVm>>(await GetFilteredAndOrderedListAsync(_db.YARD_NAME_L, lang, filter));

        public async Task<List<YardOwnerVm>> GetYardOwnerAsync(string? lang, LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly) =>
            _mapper.Map<List<YardOwnerVm>>(await GetFilteredAndOrderedListAsync(_db.YARD_OWNER_L, lang, filter));

        private async Task<List<T>> GetFilteredAndOrderedListAsync<T>(IQueryable<T> source, string? lang = "en", LookupStatusFilter? filter = LookupStatusFilter.ActiveOnly)
        {
            var query = filter switch
            {
                LookupStatusFilter.ActiveOnly => source.Where(s => EF.Property<int>(s, "STATUS") == 0),
                LookupStatusFilter.InactiveOnly => source.Where(s => EF.Property<int>(s, "STATUS") == 1),
                _ => source
            };

            query = lang?.ToLower() == "fr" ? query.OrderBy(q => EF.Property<string>(q, "DESC_FRE")) : query.OrderBy(q => EF.Property<string>(q, "DESC_ENG"));

            return await query.ToListAsync();
        }
    }
}



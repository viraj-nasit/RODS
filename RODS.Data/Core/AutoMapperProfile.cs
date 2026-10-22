using AutoMapper;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Utilities;

namespace TSB.RODS.Data.Core
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            #region Config
            SourceMemberNamingConvention = UpperUnderscoreToPascalNamingConvention.Instance;
            DestinationMemberNamingConvention = PascalCaseNamingConvention.Instance;
            #endregion

            #region Occurrences
            CreateMap<OCCURRENCE, OccurrenceVm>().ReverseMap();
            #endregion

            #region NotificationDetails
            CreateMap<INVESTIGATION_TEAM, InvestigationTeamVm>().ReverseMap();
            CreateMap<INVEST_TEAM_OTHER_RPT, InvestTeamOtheRPTVm>().ReverseMap();
            CreateMap<TC_LOCATION, TcLocationVm>().ReverseMap();
            #endregion

            #region Crossings
            CreateMap<AWD, AwdVm>().ReverseMap();
            CreateMap<CROSSING, CrossingVm>().ReverseMap();
            CreateMap<CROSSING_VEHICLE, CrossingVehicleVm>().ReverseMap();
            #endregion

            #region Injuries
            CreateMap<OFF_TRAIN_INJURIES, OffTrainInjuriesVm>().ReverseMap();
            CreateMap<ON_TRAIN_INJURIES, OnTrainInjuriesVm>().ReverseMap();
            #endregion

            #region trespasser
            CreateMap<TRESPASSER_LIST, TrespasserListVm>().ReverseMap();
            CreateMap<TRESPASSER, TrespasserVm>().ReverseMap();
            #endregion

            #region component
            CreateMap<COMPONENT, ComponentVm>().ReverseMap();
            #endregion

            #region evacuation
            CreateMap<OCC_EVACUATION, OccEvacuationVm>().ReverseMap();
            CreateMap<EVACUATION_AGENCY, EvacuationAgencyVm>().ReverseMap();
            #endregion

            #region Summary
            CreateMap<PROPERTY_DAMAGE, PropertyDamageVm>().ReverseMap();
            #endregion

            #region Lookups
            CreateMap<ACC_INC_TYPE_L, AccIncTypeVm>().ReverseMap();
            CreateMap<ACTIVITY_TYPE_L, ActivityTypeVm>().ReverseMap();
            CreateMap<ADJ_LAND_TYPE_L, AdjLandTypeVm>().ReverseMap();
            CreateMap<AGENCY_NOTIFIED_L, AgencyNotifiedVm>().ReverseMap();
            CreateMap<AWD_FEATURE_L, AwdFeatureVm>().ReverseMap();
            CreateMap<AWD_TYPE_L, AwdTypeVm>().ReverseMap();
            CreateMap<BALLAST_TYPE_L, BallastTypeVm>().ReverseMap();
            CreateMap<BRAKE_BEAM_TYPE_L, BrakeBeamTypeVm>().ReverseMap();
            CreateMap<BRAKE_TEST_TYPE_L, BrakeTestTypeVm>().ReverseMap();
            CreateMap<CarLoadStatusVm, CarLoadStatusVm>().ReverseMap();
            CreateMap<CAUSE_CODE_L, CauseCodeVm>().ReverseMap();
            CreateMap<CITY_TOWN_L, CityTownVm>().ReverseMap();
            CreateMap<CLASS_L, ClassVm>().ReverseMap();
            CreateMap<COLLISION_TYPE_L, CollisionTypeVm>().ReverseMap();
            CreateMap<COMPONENT_MANUFACTURER_L, ComponentManufacturerVm>().ReverseMap();
            CreateMap<CONSTRUCTION_MATERIAL_L, ConstructionMaterialVm>().ReverseMap();
            CreateMap<COUPLER_TYPE_L, CouplerTypeVm>().ReverseMap();
            CreateMap<CREW_TYPE_L, CrewTypeVm>().ReverseMap();
            CreateMap<CURVATURE_DIR_L, CurvatureDirVm>().ReverseMap();
            CreateMap<CURVATURE_L, CurvatureVm>().ReverseMap();
            CreateMap<DAMAGE_LEVEL_L, DamageLevelVm>().ReverseMap();
            CreateMap<DAMAGE_LOCATION_L, DamageLocationVm>().ReverseMap();
            CreateMap<DG_MOVEMENT_AUTHORITY_L, DgMovementAuthorityVm>().ReverseMap();
            CreateMap<DG_RELEASE_LOCATION_L, DgReleaseLocationVm>().ReverseMap();
            CreateMap<DISCOVERED_BY_L, DiscoveredByVm>().ReverseMap();
            CreateMap<DITCHLIGHT_L, DitchlightVm>().ReverseMap();
            CreateMap<DRAFT_GEAR_TYPE_L, DraftGearTypeVm>().ReverseMap();
            CreateMap<DRAFT_LOCATION_L, DraftLocationVm>().ReverseMap();
            CreateMap<DRIVER_ACTION_L, DriverActionVm>().ReverseMap();
            CreateMap<DRIVER_VISIBILITY_TYPE_L, DriverVisibilityTypeVm>().ReverseMap();
            CreateMap<DIRECTION_L, DirectionVm>().ReverseMap();
            CreateMap<DUTY_CALL_L, DutyCallVm>().ReverseMap();
            CreateMap<EASE_OF_EGRESS_L, EaseOfEgressVm>().ReverseMap();
            CreateMap<EGRESS_DIFFICULT_L, EgressDifficultVm>().ReverseMap();
            CreateMap<EGRESS_ROUTE_TYPE_L, EgressRouteTypeVm>().ReverseMap();
            CreateMap<EMERGENCY_EQUIPMENT_L, EmergencyEquipmentVm>().ReverseMap();
            CreateMap<ENTRY_POINT_L, EntryPointVm>().ReverseMap();
            CreateMap<EVAC_AGENCY_L, EvacAgencyVm>().ReverseMap();
            CreateMap<FENCE_CONDITION_L, FenceConditionVm>().ReverseMap();
            CreateMap<FROG_TYPE_L, FrogTypeVm>().ReverseMap();
            CreateMap<FUEL_LOST_TYPE_L, FuelLostTypeVm>().ReverseMap();
            CreateMap<GENDER_L, GenderVm>().ReverseMap();
            CreateMap<GROUND_CONDITION_TYPE_L, GroundConditionTypeVm>().ReverseMap();
            CreateMap<HANDBRAKE_TYPE_L, HandbrakeTypeVm>().ReverseMap();
            CreateMap<HEADLIGHT_L, HeadlightVm>().ReverseMap();
            CreateMap<HWY_SIGN_TYPE_L, HwySignTypeVm>().ReverseMap();
            CreateMap<INDIVIDUAL_ROLE_L, IndividualRoleVm>().ReverseMap();
            CreateMap<JOURNAL_SIZE_L, JournalSizeVm>().ReverseMap();
            CreateMap<LAB_NAME_L, LabNameVm>().ReverseMap();
            CreateMap<LANGUAGE_L, LanguageVm>().ReverseMap();
            CreateMap<LIGHT_CONDITION_L, LightConditionVm>().ReverseMap();
            CreateMap<LOCATION_L, LocationVm>().ReverseMap();
            CreateMap<MAIN_TRACK_AUTHORIZATION_L, MainTrackAuthorizationVm>().ReverseMap();
            CreateMap<MEDICAL_CONDITION_L, MedicalConditionVm>().ReverseMap();
            CreateMap<METALLURGY_L, MetallurgyVm>().ReverseMap();
            CreateMap<MOTIVE_POWER_CONTROL_L, MotivePowerControlVm>().ReverseMap();
            CreateMap<MOVEMENT_CONTROL_TYPE_L, MovementControlTypeVm>().ReverseMap();
            CreateMap<NON_DG_CARGO_L, NonDgCargoVm>().ReverseMap();
            CreateMap<OCC_TYPE_L, OccTypeVm>().ReverseMap();
            CreateMap<OTHER_REPORTS_RECEIVED_L, OtherReportsReceivedVm>().ReverseMap();
            CreateMap<PART_NAME_L, PartNameVm>().ReverseMap();
            CreateMap<PRECIPITATION_INTENSITY_L, PrecipitationIntensityVm>().ReverseMap();
            CreateMap<PRECIPITATION_TYPE_L, PrecipitationTypeVm>().ReverseMap();
            CreateMap<PRODUCT_TYPE_L, ProductTypeVm>().ReverseMap();
            CreateMap<PROVINCE_L, ProvinceVm>().ReverseMap();
            CreateMap<PROPERTY_TYPE_L, PropertyTypeVm>().ReverseMap();
            CreateMap<RAIL_INSTALLED_L, RailInstalledVm>().ReverseMap();
            CreateMap<RAIL_MANUFACTURER_L, RailManufacturerVm>().ReverseMap();
            CreateMap<RAIL_TYPE_L, RailTypeVm>().ReverseMap();
            CreateMap<REGION_L, RegionVm>().ReverseMap();
            CreateMap<RELEASE_TYPE_L, ReleaseTypeVm>().ReverseMap();
            CreateMap<REPORTED_BY_L, ReportedByVm>().ReverseMap();
            CreateMap<REPORTING_CO_L, ReportingCoVm>().ReverseMap();
            CreateMap<ROAD_CONDITION_L, RoadConditionVm>().ReverseMap();
            CreateMap<RS_TYPE_L, RsTypeVm>().ReverseMap();
            CreateMap<SBU_TYPE_L, SbuTypeVm>().ReverseMap();
            CreateMap<SHIPPING_TYPE_L, ShippingTypeVm>().ReverseMap();
            CreateMap<SIGNAL_APPLICATION_L, SignalApplicationVm>().ReverseMap();
            CreateMap<SIGNAL_TYPE_L, SignalTypeVm>().ReverseMap();
            CreateMap<SIGN_CONDITION_L, SignConditionVm>().ReverseMap();
            CreateMap<SILL_TYPE_L, SillTypeVm>().ReverseMap();
            CreateMap<SKY_CONDITION_L, SkyConditionVm>().ReverseMap();
            CreateMap<STATION_L, StationVm>().ReverseMap();
            CreateMap<STATION_LAST_CERT_CAR_L, StationLastCertCarVm>().ReverseMap();
            CreateMap<STATS_CATEGORY_L, StatsCategoryVm>().ReverseMap();
            CreateMap<STRUCTURE_TYPE_L, StructureTypeVm>().ReverseMap();
            CreateMap<SUBD_NAME_L, SubdNameVm>().ReverseMap();
            CreateMap<SUBD_OWNER_L, SubdOwnerVm>().ReverseMap();
            CreateMap<SUBGRADE_TYPE_L, SubgradeTypeVm>().ReverseMap();
            CreateMap<SWITCH_DIR_L, SwitchDirVm>().ReverseMap();
            CreateMap<SWITCH_POSITION_L, SwitchPositionVm>().ReverseMap();
            CreateMap<TANK_SPEC_INIT_L, TankSpecInitVm>().ReverseMap();
            CreateMap<TANK_SPEC_L, TankSpecVm>().ReverseMap();
            CreateMap<TIBS_L, TibsVm>().ReverseMap();
            CreateMap<TIE_MATERIAL_TYPE_L, TieMaterialTypeVm>().ReverseMap();
            CreateMap<TIE_PLATE_TYPE_L, TiePlateTypeVm>().ReverseMap();
            CreateMap<TIMEZONE_L, TimezoneVm>().ReverseMap();
            CreateMap<TOPOGRAPHY_L, TopographyVm>().ReverseMap();
            CreateMap<TRACK_FASTENER_TYPE_L, TrackFastenerTypeVm>().ReverseMap();
            CreateMap<TRACK_GRADIENT_L, TrackGradientVm>().ReverseMap();
            CreateMap<TRACK_INSPECT_TYPE_L, TrackInspectTypeVm>().ReverseMap();
            CreateMap<TRACK_OWNER_L, TrackOwnerVm>().ReverseMap();
            CreateMap<TRACK_TYPE_L, TrackTypeVm>().ReverseMap();
            CreateMap<TRAIN_CONTROL_L, TrainControlVm>().ReverseMap();
            CreateMap<TRAIN_OPERATOR_L, TrainOperatorVm>().ReverseMap();
            CreateMap<TRAIN_TYPE_L, TrainTypeVm>().ReverseMap();
            CreateMap<TRAIN_VISIBILITY_TYPE_L, TrainVisibilityTypeVm>().ReverseMap();
            CreateMap<TURNOUT_DIR_L, TurnoutDirVm>().ReverseMap();
            CreateMap<TURNOUT_SWITCH_TYPE_L, TurnoutSwitchTypeVm>().ReverseMap();
            CreateMap<VEHICLE_TYPE_L, VehicleTypeVm>().ReverseMap();
            CreateMap<WAYSIDE_INSTALL_TYPE_L, WaysideInstallTypeVm>().ReverseMap();
            CreateMap<WEATHER_SOURCE_L, WeatherSourceVm>().ReverseMap();
            CreateMap<WHEEL_CLASS_L, WheelClassVm>().ReverseMap();
            CreateMap<WHEEL_DIAMETER_L, WheelDiameterVm>().ReverseMap();
            CreateMap<WHEEL_TYPE_L, WheelTypeVm>().ReverseMap();
            CreateMap<WIND_L, WindVm>().ReverseMap();
            CreateMap<XING_IMPACT_TYPE_L, XingImpactTypeVm>().ReverseMap();
            CreateMap<XING_LOCATION_L, XingLocationVm>().ReverseMap();
            CreateMap<XING_ROAD_APPROACH_L, XingRoadApproachVm>().ReverseMap();
            CreateMap<XING_SIGHTLINE_L, XingSightlineVm>().ReverseMap();
            CreateMap<XING_TYPE_L, XingTypeVm>().ReverseMap();
            CreateMap<YARD_NAME_L, YardNameVm>().ReverseMap();
            CreateMap<YARD_OWNER_L, YardOwnerVm>().ReverseMap();
            CreateMap<YARD_TYPE_L, YardTypeVm>().ReverseMap();
            #endregion

            #region Medical Individual
            CreateMap<MEDICAL_INDIVIDUAL, MedicalIndividualVm>().ReverseMap();
            #endregion

            #region Environemnt Condition
            CreateMap<ENVIRO_CONDITION, EnviroConditionVm>().ReverseMap();
            #endregion

            #region Missing Mandatory
            CreateMap<MissingMandatoryConditions, MissingMandatoryConditions>().ReverseMap();
            #endregion
        }
    }
}

using AutoMapper;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Mappings;

public sealed class OccurrenceOverviewMappingProfile : Profile
{
    public OccurrenceOverviewMappingProfile()
    {
        SourceMemberNamingConvention = ExactMatchNamingConvention.Instance;
        DestinationMemberNamingConvention = ExactMatchNamingConvention.Instance;

        CreateMap<UpdateOccurrenceOverviewRequest, OCCURRENCE>(MemberList.Source)
            .ForSourceMember(s => s.ContributingCauseChange, o => o.DoNotValidate())
            .ForMember(d => d.OCC_TYPE_ID, o => o.MapFrom(s => s.OccTypeId))
            .ForMember(d => d.ACC_INC_TYPE_ID, o => o.MapFrom(s => s.AccIncTypeId))
            .ForMember(d => d.SUBD_OWNER_ID, o => o.MapFrom(s => s.SubdOwnerId))
            .ForMember(d => d.SUBD_NAME_ID, o => o.MapFrom(s => s.SubdNameId))
            .ForMember(d => d.SUBD_MILEAGE, o => o.MapFrom(s => s.SubdMileage))
            .ForMember(d => d.ACTIVITY_TYPE_ID, o => o.MapFrom(s => s.ActivityTypeId))
            .ForMember(d => d.COLLISION_TYPE_ID, o => o.MapFrom(s => s.CollisionTypeId))
            .ForMember(d => d.NO_TRAIN_INVOLVED, o => o.MapFrom(s => s.NoTrainInvolved))
            .ForMember(d => d.SPUR_NAME, o => o.MapFrom(s => s.SpurName))
            .ForMember(d => d.SPUR_MILEAGE, o => o.MapFrom(s => s.SpurMileage))
            .ForMember(d => d.PROVINCE_ID, o => o.MapFrom(s => s.ProvinceId))
            .ForMember(d => d.PLACE_ID, o => o.MapFrom(s => s.PlaceId))
            .ForMember(d => d.CITY_TOWN_ID, o => o.MapFrom(s => s.CityTownId))
            .ForMember(d => d.PRIME_RWY_CAUSE_CODE_ID, o => o.MapFrom(s => s.PrimeRwyCauseCodeId))
            .ForMember(d => d.FRA_REPORTABLE_IND, o => o.MapFrom(s => s.FraReportableInd))
            .ForMember(d => d.COLLISION_RISK_IND, o => o.MapFrom(s => s.CollisionRiskInd))
            .ForMember(d => d.AFTER_DERAIL_IND, o => o.MapFrom(s => s.AfterDerailInd))
            .ForMember(d => d.FIRE_IND, o => o.MapFrom(s => s.FireInd))
            .ForMember(d => d.EXPLOSION_IND, o => o.MapFrom(s => s.ExplosionInd))
            .ForMember(d => d.EVACUATION_IND, o => o.MapFrom(s => s.EvacuationInd))
            .ForMember(d => d.FUEL_LOST_IND, o => o.MapFrom(s => s.FuelLostInd))
            .ForMember(d => d.INJURIES_IND, o => o.MapFrom(s => s.InjuriesInd))
            .ForMember(d => d.DG_RELEASED_NOT_FROM_DG_CARS_IND, o => o.MapFrom(s => s.DgReleasedNotFromDgCarsInd))
            .ForMember(d => d.RUNAWAY_ROLLING_STOCK_IND, o => o.MapFrom(s => s.RunawayRollingStockInd))
            .ForMember(d => d.WL_DERAIL_IND, o => o.MapFrom(s => s.WlDerailInd))
            .ForMember(d => d.WL_SECUREMENT_IND, o => o.MapFrom(s => s.WlSecurementInd))
            .ForMember(d => d.WL_SWITCHING_WITHOUT_AIR_IND, o => o.MapFrom(s => s.WlSwitchingWithoutAirInd))
            .ForMember(d => d.WL_LOSS_OF_CONTROL_IND, o => o.MapFrom(s => s.WlLossOfControlInd))
            .ForMember(d => d.TOT_RS_INVOLVED, o => o.MapFrom(s => s.TotRsInvolved))
            .ForMember(d => d.DG_CARS_INVOLVED_IND, o => o.MapFrom(s => s.DgCarsInvolvedInd))
            .ForMember(d => d.TOT_DG_CARS_INVOLVED, o => o.MapFrom(s => s.TotDgCarsInvolved))
            .ForMember(d => d.DG_RELEASED_CAR_IND, o => o.MapFrom(s => s.DgReleasedCarInd))
            .ForMember(d => d.TOT_DG_RELEASED_CAR, o => o.MapFrom(s => s.TotDgReleasedCar))
            .ForMember(d => d.DERAILED_RS_IND, o => o.MapFrom(s => s.DerailedRsInd))
            .ForMember(d => d.TOT_DERAILED_RS, o => o.MapFrom(s => s.TotDerailedRs));
    }
}

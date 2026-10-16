using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class OccurrenceVm
    {
        #region properties
        public int OccId { get; set; }

        public string OccNo { get; set; } = null!;

        public DateTime OccDt { get; set; }

        public int OccYear { get; set; }

        public int? OccTime { get; set; }

        public int? TimezoneId { get; set; }

        public int ClassId { get; set; }

        public int OccTypeId { get; set; }

        public int? NoTrainInvolved { get; set; }

        public int? AccIncTypeId { get; set; }

        public int? ActivityTypeId { get; set; }

        public int? CollisionTypeId { get; set; }

        public int? SubdOwnerId { get; set; }

        public int? SubdNameId { get; set; }

        public decimal? SubdMileage { get; set; }

        public string? SubdOwnerAbbrevEng { get; set; }

        public int? ProvinceId { get; set; }

        public int? PlaceId { get; set; }

        public int? CityTownId { get; set; }

        public int? CollisionRiskInd { get; set; }

        public int? AfterDerailInd { get; set; }

        public int? FireInd { get; set; }

        public int? ExplosionInd { get; set; }

        public int? EvacuationInd { get; set; }

        public int? FuelLostInd { get; set; }

        public int? TotRsInvolved { get; set; }

        public int? DgCarsInvolvedInd { get; set; }

        public int? TotDgCarsInvolved { get; set; }

        public int? DgReleasedCarInd { get; set; }

        public int? TotDgReleasedCar { get; set; }

        public int? DerailedRsInd { get; set; }

        public int? TotDerailedRs { get; set; }

        public int? InjuriesInd { get; set; }

        public int? CombinationInd { get; set; }

        public string? InitialSummary { get; set; }

        public string? CurrentSummary { get; set; }

        public DateTime? EntryDt { get; set; }

        public DateTime? ReleaseDt { get; set; }

        public DateTime? CloseoutIicDt { get; set; }

        public DateTime? CloseoutHopocDt { get; set; }

        public DateTime? CloseoutReportDt { get; set; }

        public int? IicReviewedInd { get; set; }

        public int? HopocReviewedInd { get; set; }

        public int? ReconciliatorReviewedInd { get; set; }

        public string? OccClassRationale { get; set; }

        public int? ActCondInd { get; set; }

        public int? AtipApprovedInd { get; set; }

        public string? AtipApprovedUser { get; set; }

        public DateTime? AtipApprovedDate { get; set; }

        public string? SpurName { get; set; }

        public decimal? SpurMileage { get; set; }

        public int? FraReportableInd { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }

        public int? RegionOccId { get; set; }

        public string? WsUrl { get; set; }

        public int? PrimeRwyCauseCodeId { get; set; }

        public int? DgReleasedNotFromDgCarsInd { get; set; }

        public int? RunawayRollingStockInd { get; set; }

        public DateTime? DailyReleasedDt { get; set; }

        public string? DailyReleasedBy { get; set; }

        public string? RailwaySummary { get; set; }

        public int? WlDerailInd { get; set; }

        public int? WlSecurementInd { get; set; }

        public int? WlSwitchingWithoutAirInd { get; set; }

        public int? WlLossOfControlInd { get; set; }

        public string OccClassDisplayEng { get; set; }

        public string TimeZoneDisplayEng { get; set; }

        public InvestigationTeamVm InvestigationTeam { get; set; }
        #endregion
        public OccurrenceVm()
        {

        }


        public OccurrenceVm(OCCURRENCE? occDB)
        {
            if (occDB == null) return;

            OccId = occDB.OCC_ID;
            OccNo = occDB.OCC_NO;
            ReleaseDt = occDB.RELEASE_DT;
            ClassId = occDB.CLASS_ID;
            OccDt = occDB.OCC_DT;
            OccYear = occDB.OCC_YEAR;
            OccTime = occDB.OCC_TIME;
            TimezoneId = occDB.TIMEZONE_ID;
            OccTypeId = occDB.OCC_TYPE_ID;
            NoTrainInvolved = occDB.NO_TRAIN_INVOLVED;
            AccIncTypeId = occDB.ACC_INC_TYPE_ID;
            ActivityTypeId = occDB.ACTIVITY_TYPE_ID;
            CollisionTypeId = occDB.COLLISION_TYPE_ID;
            SubdOwnerId = occDB.SUBD_OWNER_ID;
            SubdNameId = occDB.SUBD_NAME_ID;
            SubdMileage = occDB.SUBD_MILEAGE;
            SubdOwnerAbbrevEng = occDB.SUBD_OWNER_ABBREV_ENG;
            ProvinceId = occDB.PROVINCE_ID;
            PlaceId = occDB.PLACE_ID;
            CityTownId = occDB.CITY_TOWN_ID;
            CollisionRiskInd = occDB.COLLISION_RISK_IND;
            AfterDerailInd = occDB.AFTER_DERAIL_IND;
            FireInd = occDB.FIRE_IND;
            ExplosionInd = occDB.EXPLOSION_IND;
            EvacuationInd = occDB.EVACUATION_IND;
            FuelLostInd = occDB.FUEL_LOST_IND;
            TotRsInvolved = occDB.TOT_RS_INVOLVED;
            DgCarsInvolvedInd = occDB.DG_CARS_INVOLVED_IND;
            TotDgCarsInvolved = occDB.TOT_DG_CARS_INVOLVED;
            DgReleasedCarInd = occDB.DG_RELEASED_CAR_IND;
            TotDgReleasedCar = occDB.TOT_DG_RELEASED_CAR;
            DerailedRsInd = occDB.DERAILED_RS_IND;
            TotDerailedRs = occDB.TOT_DERAILED_RS;
            InjuriesInd = occDB.INJURIES_IND;
            CombinationInd = occDB.COMBINATION_IND;
            InitialSummary = occDB.INITIAL_SUMMARY;
            CurrentSummary = occDB.CURRENT_SUMMARY;
            EntryDt = occDB.ENTRY_DT;
            ReleaseDt = occDB.RELEASE_DT;
            CloseoutIicDt = occDB.CLOSEOUT_IIC_DT;
            CloseoutHopocDt = occDB.CLOSEOUT_HOPOC_DT;
            CloseoutReportDt = occDB.CLOSEOUT_REPORT_DT;
            IicReviewedInd = occDB.IIC_REVIEWED_IND;
            HopocReviewedInd = occDB.HOPOC_REVIEWED_IND;
            ReconciliatorReviewedInd = occDB.RECONCILIATOR_REVIEWED_IND;
            OccClassRationale = occDB.OCC_CLASS_RATIONALE;
            ActCondInd = occDB.ACT_COND_IND;
            AtipApprovedInd = occDB.ATIP_APPROVED_IND;
            AtipApprovedUser = occDB.ATIP_APPROVED_USER;
            AtipApprovedDate = occDB.ATIP_APPROVED_DATE;
            SpurName = occDB.SPUR_NAME;
            SpurMileage = occDB.SPUR_MILEAGE;
            FraReportableInd = occDB.FRA_REPORTABLE_IND;
            LastUpdateUser = occDB.LAST_UPDATE_USER;
            LastUpdateDt = occDB.LAST_UPDATE_DT;
            RegionOccId = occDB.REGION_OCC_ID;
            WsUrl = occDB.WS_URL;
            PrimeRwyCauseCodeId = occDB.PRIME_RWY_CAUSE_CODE_ID;
            DgReleasedNotFromDgCarsInd = occDB.DG_RELEASED_NOT_FROM_DG_CARS_IND;
            RunawayRollingStockInd = occDB.RUNAWAY_ROLLING_STOCK_IND;
            DailyReleasedDt = occDB.DAILY_RELEASED_DT;
            DailyReleasedBy = occDB.DAILY_RELEASED_BY;
            RailwaySummary = occDB.RAILWAY_SUMMARY;
            WlDerailInd = occDB.WL_DERAIL_IND;
            WlSecurementInd = occDB.WL_SECUREMENT_IND;
            WlSwitchingWithoutAirInd = occDB.WL_SWITCHING_WITHOUT_AIR_IND;
            WlLossOfControlInd = occDB.WL_LOSS_OF_CONTROL_IND;
        }

        public OCCURRENCE ToEntity(OCCURRENCE? occDB = null)
        {
            occDB = occDB ?? new OCCURRENCE();

            occDB.OCC_ID = OccId;
            occDB.OCC_NO = OccNo;
            occDB.RELEASE_DT = ReleaseDt;
            occDB.CLASS_ID = ClassId;
            occDB.OCC_DT = OccDt;
            occDB.OCC_YEAR = OccYear;
            occDB.OCC_TIME = OccTime;
            occDB.TIMEZONE_ID = TimezoneId;
            occDB.OCC_TYPE_ID = OccTypeId;
            occDB.NO_TRAIN_INVOLVED = NoTrainInvolved;
            occDB.ACC_INC_TYPE_ID = AccIncTypeId;
            occDB.ACTIVITY_TYPE_ID = ActivityTypeId;
            occDB.COLLISION_TYPE_ID = CollisionTypeId;
            occDB.SUBD_OWNER_ID = SubdOwnerId;
            occDB.SUBD_NAME_ID = SubdNameId;
            occDB.SUBD_MILEAGE = SubdMileage;
            occDB.SUBD_OWNER_ABBREV_ENG = SubdOwnerAbbrevEng;
            occDB.PROVINCE_ID = ProvinceId;
            occDB.PLACE_ID = PlaceId;
            occDB.CITY_TOWN_ID = CityTownId;
            occDB.COLLISION_RISK_IND = CollisionRiskInd;
            occDB.AFTER_DERAIL_IND = AfterDerailInd;
            occDB.FIRE_IND = FireInd;
            occDB.EXPLOSION_IND = ExplosionInd;
            occDB.EVACUATION_IND = EvacuationInd;
            occDB.FUEL_LOST_IND = FuelLostInd;
            occDB.TOT_RS_INVOLVED = TotRsInvolved;
            occDB.DG_CARS_INVOLVED_IND = DgCarsInvolvedInd;
            occDB.TOT_DG_CARS_INVOLVED = TotDgCarsInvolved;
            occDB.DG_RELEASED_CAR_IND = DgReleasedCarInd;
            occDB.TOT_DG_RELEASED_CAR = TotDgReleasedCar;
            occDB.DERAILED_RS_IND = DerailedRsInd;
            occDB.TOT_DERAILED_RS = TotDerailedRs;
            occDB.INJURIES_IND = InjuriesInd;
            occDB.COMBINATION_IND = CombinationInd;
            occDB.INITIAL_SUMMARY = InitialSummary;
            occDB.CURRENT_SUMMARY = CurrentSummary;
            occDB.ENTRY_DT = EntryDt;
            occDB.RELEASE_DT = ReleaseDt;
            occDB.CLOSEOUT_IIC_DT = CloseoutIicDt;
            occDB.CLOSEOUT_HOPOC_DT = CloseoutHopocDt;
            occDB.CLOSEOUT_REPORT_DT = CloseoutReportDt;
            occDB.IIC_REVIEWED_IND = IicReviewedInd;
            occDB.HOPOC_REVIEWED_IND = HopocReviewedInd;
            occDB.RECONCILIATOR_REVIEWED_IND = ReconciliatorReviewedInd;
            occDB.OCC_CLASS_RATIONALE = OccClassRationale;
            occDB.ACT_COND_IND = ActCondInd;
            occDB.ATIP_APPROVED_IND = AtipApprovedInd;
            occDB.ATIP_APPROVED_USER = AtipApprovedUser;
            occDB.ATIP_APPROVED_DATE = AtipApprovedDate;
            occDB.SPUR_NAME = SpurName;
            occDB.SPUR_MILEAGE = SpurMileage;
            occDB.FRA_REPORTABLE_IND = FraReportableInd;
            occDB.LAST_UPDATE_USER = LastUpdateUser;
            occDB.LAST_UPDATE_DT = LastUpdateDt;
            occDB.REGION_OCC_ID = RegionOccId;
            occDB.WS_URL = WsUrl;
            occDB.PRIME_RWY_CAUSE_CODE_ID = PrimeRwyCauseCodeId;
            occDB.DG_RELEASED_NOT_FROM_DG_CARS_IND = DgReleasedNotFromDgCarsInd;
            occDB.RUNAWAY_ROLLING_STOCK_IND = RunawayRollingStockInd;
            occDB.DAILY_RELEASED_DT = DailyReleasedDt;
            occDB.DAILY_RELEASED_BY = DailyReleasedBy;
            occDB.RAILWAY_SUMMARY = RailwaySummary;
            occDB.WL_DERAIL_IND = WlDerailInd;
            occDB.WL_SECUREMENT_IND = WlSecurementInd;
            occDB.WL_SWITCHING_WITHOUT_AIR_IND = WlSwitchingWithoutAirInd;
            occDB.WL_LOSS_OF_CONTROL_IND = WlLossOfControlInd;

            return occDB;
        }

    }
}

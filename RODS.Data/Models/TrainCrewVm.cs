using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class TrainCrewVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public int TRAIN_SEQ { get; set; }

        public int CREW_SEQ { get; set; }

        public string OCC_NO { get; set; } = null!;

        public string? CREW_NAME { get; set; }

        public int? CREW_QUALIFIED_IND { get; set; }

        public int? CREW_TYPE_ID { get; set; }

        public int? SERVICE_YRS { get; set; }

        public int? IN_POSITION_YRS { get; set; }

        public int? DUTY_CALL_ID { get; set; }

        public DateTime? LAST_TRIP_OVER_TERRITORY_DT { get; set; }

        public int? ON_DUTY_HRS { get; set; }

        public int? IN_OPERATION_HRS { get; set; }

        public int? WORK_LAST_24HRS { get; set; }

        public int? WORK_LAST_3DAYS { get; set; }

        public int? TIME_OF_DAY_IND { get; set; }

        public int? CIRCADIAN_DISRUPTION_IND { get; set; }

        public int? HRS_AWAKE_IND { get; set; }

        public int? QUALITY_OF_SLEEP_IND { get; set; }

        public int? SLEEP_DEBT_IND { get; set; }

        public int? TIME_SINCE_LAST_SLEEP_HRS { get; set; }

        public int? TIME_OF_SLEEP_FROM { get; set; }

        public int? TIME_OF_SLEEP_TO { get; set; }

        public decimal? DURATION_OF_SLEEP { get; set; }

        public string? SLEEP_IN_LAST_72HRS { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }
        #endregion
        public TrainCrewVm()
        {

        }


        public TrainCrewVm(TRAIN_CREW? db)
        {
            if (db == null) return;
            OCC_ID = db.OCC_ID;
            TRAIN_SEQ = db.TRAIN_SEQ;
            CREW_SEQ = db.CREW_SEQ;
            OCC_NO = db.OCC_NO;
            CREW_NAME = db.CREW_NAME;
            CREW_QUALIFIED_IND = db.CREW_QUALIFIED_IND;
            CREW_TYPE_ID = db.CREW_TYPE_ID;
            SERVICE_YRS = db.SERVICE_YRS;
            IN_POSITION_YRS = db.IN_POSITION_YRS;
            DUTY_CALL_ID = db.DUTY_CALL_ID;
            LAST_TRIP_OVER_TERRITORY_DT = db.LAST_TRIP_OVER_TERRITORY_DT;
            ON_DUTY_HRS = db.ON_DUTY_HRS;
            IN_OPERATION_HRS = db.IN_OPERATION_HRS;
            WORK_LAST_24HRS = db.WORK_LAST_24HRS;
            WORK_LAST_3DAYS = db.WORK_LAST_3DAYS;
            TIME_OF_DAY_IND = db.TIME_OF_DAY_IND;
            CIRCADIAN_DISRUPTION_IND = db.CIRCADIAN_DISRUPTION_IND;
            HRS_AWAKE_IND = db.HRS_AWAKE_IND;
            QUALITY_OF_SLEEP_IND = db.QUALITY_OF_SLEEP_IND;
            SLEEP_DEBT_IND = db.SLEEP_DEBT_IND;
            TIME_SINCE_LAST_SLEEP_HRS = db.TIME_SINCE_LAST_SLEEP_HRS;
            TIME_OF_SLEEP_FROM = db.TIME_OF_SLEEP_FROM;
            TIME_OF_SLEEP_TO = db.TIME_OF_SLEEP_TO;
            DURATION_OF_SLEEP = db.DURATION_OF_SLEEP;
            SLEEP_IN_LAST_72HRS = db.SLEEP_IN_LAST_72HRS;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;
        }

        public TRAIN_CREW ToEntity(TRAIN_CREW? db = null)
        {
            db = db ?? new TRAIN_CREW();

            db.OCC_ID = OCC_ID;
            db.TRAIN_SEQ = TRAIN_SEQ;
            db.CREW_SEQ = CREW_SEQ;
            db.OCC_NO = OCC_NO;
            db.CREW_NAME = CREW_NAME;
            db.CREW_QUALIFIED_IND = CREW_QUALIFIED_IND;
            db.CREW_TYPE_ID = CREW_TYPE_ID;
            db.SERVICE_YRS = SERVICE_YRS;
            db.IN_POSITION_YRS = IN_POSITION_YRS;
            db.DUTY_CALL_ID = DUTY_CALL_ID;
            db.LAST_TRIP_OVER_TERRITORY_DT = LAST_TRIP_OVER_TERRITORY_DT;
            db.ON_DUTY_HRS = ON_DUTY_HRS;
            db.IN_OPERATION_HRS = IN_OPERATION_HRS;
            db.WORK_LAST_24HRS = WORK_LAST_24HRS;
            db.WORK_LAST_3DAYS = WORK_LAST_3DAYS;
            db.TIME_OF_DAY_IND = TIME_OF_DAY_IND;
            db.CIRCADIAN_DISRUPTION_IND = CIRCADIAN_DISRUPTION_IND;
            db.HRS_AWAKE_IND = HRS_AWAKE_IND;
            db.QUALITY_OF_SLEEP_IND = QUALITY_OF_SLEEP_IND;
            db.SLEEP_DEBT_IND = SLEEP_DEBT_IND;
            db.TIME_SINCE_LAST_SLEEP_HRS = TIME_SINCE_LAST_SLEEP_HRS;
            db.TIME_OF_SLEEP_FROM = TIME_OF_SLEEP_FROM;
            db.TIME_OF_SLEEP_TO = TIME_OF_SLEEP_TO;
            db.DURATION_OF_SLEEP = DURATION_OF_SLEEP;
            db.SLEEP_IN_LAST_72HRS = SLEEP_IN_LAST_72HRS;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return db;
        }

    }
}

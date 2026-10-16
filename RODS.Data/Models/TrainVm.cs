using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class TrainVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public int TRAIN_SEQ { get; set; }

        public string OCC_NO { get; set; } = null!;

        public string TRAIN_NO_NAME { get; set; } = null!;

        public int? TRAIN_TYPE_ID { get; set; }

        public int? TRAIN_OPERATOR_ID { get; set; }

        public int? TIMETABLE_DIR_ID { get; set; }

        public int? NO_CARS { get; set; }

        public int? NO_LOCOMOTIVES { get; set; }

        public string? LEAD_LOCOMOTIVE_NO { get; set; }

        public int? NO_LOADED_CARS { get; set; }

        public int? NO_EMPTY_CARS { get; set; }

        public int? NO_DG_CARS { get; set; }

        public int? TRAIN_LENGTH_FT { get; set; }

        public int? TRAIN_TONNAGE { get; set; }

        public int? CABOOSE_PRESENT_IND { get; set; }

        public int? DITCHLIGHT_ID { get; set; }

        public int? HEADLIGHT_ID { get; set; }

        public int? TIBS_ID { get; set; }

        public int? SBU_TYPE_ID { get; set; }

        public int? DERAIL_1ST_POSITION { get; set; }

        public int? TRAIN_ORIGIN_ID { get; set; }

        public int? TRAIN_DESTINATION_ID { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public TrainVm()
        {

        }


        public TrainVm(TRAIN? db)
        {
            if (db == null) return;
            OCC_ID = db.OCC_ID;
            TRAIN_SEQ = db.TRAIN_SEQ;
            OCC_NO = db.OCC_NO;
            TRAIN_NO_NAME = db.TRAIN_NO_NAME;
            TRAIN_TYPE_ID = db.TRAIN_TYPE_ID;
            TRAIN_OPERATOR_ID = db.TRAIN_OPERATOR_ID;
            TIMETABLE_DIR_ID = db.TIMETABLE_DIR_ID;
            NO_CARS = db.NO_CARS;
            NO_LOCOMOTIVES = db.NO_LOCOMOTIVES;
            LEAD_LOCOMOTIVE_NO = db.LEAD_LOCOMOTIVE_NO;
            NO_LOADED_CARS = db.NO_LOADED_CARS;
            NO_EMPTY_CARS = db.NO_EMPTY_CARS;
            NO_DG_CARS = db.NO_DG_CARS;
            TRAIN_LENGTH_FT = db.TRAIN_LENGTH_FT;
            TRAIN_TONNAGE = db.TRAIN_TONNAGE;
            CABOOSE_PRESENT_IND = db.CABOOSE_PRESENT_IND;
            DITCHLIGHT_ID = db.DITCHLIGHT_ID;
            HEADLIGHT_ID = db.HEADLIGHT_ID;
            TIBS_ID = db.TIBS_ID;
            SBU_TYPE_ID = db.SBU_TYPE_ID;
            DERAIL_1ST_POSITION = db.DERAIL_1ST_POSITION;
            TRAIN_ORIGIN_ID = db.TRAIN_ORIGIN_ID;
            TRAIN_DESTINATION_ID = db.TRAIN_DESTINATION_ID;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;

        }

        public TRAIN ToEntity(TRAIN? db = null)
        {
            db = db ?? new TRAIN();

            db.OCC_ID = OCC_ID;
            db.TRAIN_SEQ = TRAIN_SEQ;
            db.OCC_NO = OCC_NO;
            db.TRAIN_NO_NAME = TRAIN_NO_NAME;
            db.TRAIN_TYPE_ID = TRAIN_TYPE_ID;
            db.TRAIN_OPERATOR_ID = TRAIN_OPERATOR_ID;
            db.TIMETABLE_DIR_ID = TIMETABLE_DIR_ID;
            db.NO_CARS = NO_CARS;
            db.NO_LOCOMOTIVES = NO_LOCOMOTIVES;
            db.LEAD_LOCOMOTIVE_NO = LEAD_LOCOMOTIVE_NO;
            db.NO_LOADED_CARS = NO_LOADED_CARS;
            db.NO_EMPTY_CARS = NO_EMPTY_CARS;
            db.NO_DG_CARS = NO_DG_CARS;
            db.TRAIN_LENGTH_FT = TRAIN_LENGTH_FT;
            db.TRAIN_TONNAGE = TRAIN_TONNAGE;
            db.CABOOSE_PRESENT_IND = CABOOSE_PRESENT_IND;
            db.DITCHLIGHT_ID = DITCHLIGHT_ID;
            db.HEADLIGHT_ID = HEADLIGHT_ID;
            db.TIBS_ID = TIBS_ID;
            db.SBU_TYPE_ID = SBU_TYPE_ID;
            db.DERAIL_1ST_POSITION = DERAIL_1ST_POSITION;
            db.TRAIN_ORIGIN_ID = TRAIN_ORIGIN_ID;
            db.TRAIN_DESTINATION_ID = TRAIN_DESTINATION_ID;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return db;
        }

    }
}

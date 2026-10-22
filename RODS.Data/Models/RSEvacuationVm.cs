using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class RSEvacuationVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public int TRAIN_SEQ { get; set; }

        public int RS_INITIAL_SEQ { get; set; }

        public int RS_EVACUATION_SEQ { get; set; }

        public string OCC_NO { get; set; } = null!;

        public string RS_INITIAL_NO { get; set; } = null!;

        public int? EASE_OF_EGRESS_ID { get; set; }

        public int? EGRESS_ROUTE_TYPE_ID { get; set; }

        public int? EGRESS_DIFFICULT_IND { get; set; }

        public int? EGRESS_DIFFICULT_ID { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public RSEvacuationVm()
        {

        }


        public RSEvacuationVm(RS_EVACUATION? db)
        {
            if (db == null) return;

            OCC_ID = db.OCC_ID;
            TRAIN_SEQ = db.TRAIN_SEQ;
            RS_INITIAL_SEQ = db.RS_INITIAL_SEQ;
            RS_EVACUATION_SEQ = db.RS_EVACUATION_SEQ;
            OCC_NO = db.OCC_NO;
            RS_INITIAL_NO = db.RS_INITIAL_NO;
            EASE_OF_EGRESS_ID = db.EASE_OF_EGRESS_ID;
            EGRESS_ROUTE_TYPE_ID = db.EGRESS_ROUTE_TYPE_ID;
            EGRESS_DIFFICULT_IND = db.EGRESS_DIFFICULT_IND;
            EGRESS_DIFFICULT_ID = db.EGRESS_DIFFICULT_ID;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;

        }

        public RS_EVACUATION ToEntity(RS_EVACUATION? db = null)
        {
            db = db ?? new RS_EVACUATION();

            db.OCC_ID = OCC_ID;
            db.TRAIN_SEQ = TRAIN_SEQ;
            db.RS_INITIAL_SEQ = RS_INITIAL_SEQ;
            db.RS_EVACUATION_SEQ = RS_EVACUATION_SEQ;
            db.OCC_NO = OCC_NO;
            db.RS_INITIAL_NO = RS_INITIAL_NO;
            db.EASE_OF_EGRESS_ID = EASE_OF_EGRESS_ID;
            db.EGRESS_ROUTE_TYPE_ID = EGRESS_ROUTE_TYPE_ID;
            db.EGRESS_DIFFICULT_IND = EGRESS_DIFFICULT_IND;
            db.EGRESS_DIFFICULT_ID = EGRESS_DIFFICULT_ID;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return db;
        }

    }
}

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class RollingStockVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public int TRAIN_SEQ { get; set; }

        public int RS_INITIAL_SEQ { get; set; }

        public string RS_INITIAL_NO { get; set; } = null!;

        public string RS_INITIAL { get; set; } = null!;

        public int RS_NO { get; set; }

        public string? RS_QUAL { get; set; }

        public string OCC_NO { get; set; } = null!;

        public int? RS_TYPE_ID { get; set; }

        public int? POSITION_IN_TRAIN { get; set; }

        public int? DG_CAR_IND { get; set; }

        public int? DERAILED_RS_IND { get; set; }

        public int? DG_RELEASED_CAR_IND { get; set; }

        public int? FUEL_LOST_IND { get; set; }

        public int? FUEL_LOST_TYPE_ID { get; set; }

        public string? FUEL_LOST_QTY { get; set; }

        public int? CAR_LOAD_STATUS_ID { get; set; }

        public int? CAR_OVERLOAD_IND { get; set; }

        public int? EVAC_EGRESS_IND { get; set; }

        public int? CRASH_INFO_AVAIL_IND { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        public int? CAR_BODIES { get; set; }

        #endregion
        public RollingStockVm()
        {

        }


        public RollingStockVm(ROLLING_STOCK? db)
        {
            if (db == null) return;

            OCC_ID = db.OCC_ID;
            TRAIN_SEQ = db.TRAIN_SEQ;
            RS_INITIAL_SEQ = db.RS_INITIAL_SEQ;
            RS_INITIAL_NO = db.RS_INITIAL_NO;
            RS_INITIAL = db.RS_INITIAL;
            RS_NO = db.RS_NO;
            RS_QUAL = db.RS_QUAL;
            OCC_NO = db.OCC_NO;
            RS_TYPE_ID = db.RS_TYPE_ID;
            POSITION_IN_TRAIN = db.POSITION_IN_TRAIN;
            DG_CAR_IND = db.DG_CAR_IND;
            DERAILED_RS_IND = db.DERAILED_RS_IND;
            DG_RELEASED_CAR_IND = db.DG_RELEASED_CAR_IND;
            FUEL_LOST_IND = db.FUEL_LOST_IND;
            FUEL_LOST_TYPE_ID = db.FUEL_LOST_TYPE_ID;
            FUEL_LOST_QTY = db.FUEL_LOST_QTY;
            CAR_LOAD_STATUS_ID = db.CAR_LOAD_STATUS_ID;
            CAR_OVERLOAD_IND = db.CAR_OVERLOAD_IND;
            EVAC_EGRESS_IND = db.EVAC_EGRESS_IND;
            CRASH_INFO_AVAIL_IND = db.CRASH_INFO_AVAIL_IND;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;
            CAR_BODIES = db.CAR_BODIES;

        }

        public ROLLING_STOCK ToEntity(ROLLING_STOCK? db = null)
        {
            db = db ?? new ROLLING_STOCK();

            db.OCC_ID = OCC_ID;
            db.TRAIN_SEQ = TRAIN_SEQ;
            db.RS_INITIAL_SEQ = RS_INITIAL_SEQ;
            db.RS_INITIAL_NO = RS_INITIAL_NO;
            db.RS_INITIAL = RS_INITIAL;
            db.RS_NO = RS_NO;
            db.RS_QUAL = RS_QUAL;
            db.OCC_NO = OCC_NO;
            db.RS_TYPE_ID = RS_TYPE_ID;
            db.POSITION_IN_TRAIN = POSITION_IN_TRAIN;
            db.DG_CAR_IND = DG_CAR_IND;
            db.DERAILED_RS_IND = DERAILED_RS_IND;
            db.DG_RELEASED_CAR_IND = DG_RELEASED_CAR_IND;
            db.FUEL_LOST_IND = FUEL_LOST_IND;
            db.FUEL_LOST_TYPE_ID = FUEL_LOST_TYPE_ID;
            db.FUEL_LOST_QTY = FUEL_LOST_QTY;
            db.CAR_LOAD_STATUS_ID = CAR_LOAD_STATUS_ID;
            db.CAR_OVERLOAD_IND = CAR_OVERLOAD_IND;
            db.EVAC_EGRESS_IND = EVAC_EGRESS_IND;
            db.CRASH_INFO_AVAIL_IND = CRASH_INFO_AVAIL_IND;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;
            db.CAR_BODIES = CAR_BODIES;

            return db;
        }

    }
}

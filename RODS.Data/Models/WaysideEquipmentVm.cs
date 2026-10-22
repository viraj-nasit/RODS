using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class WaysideEquipmentVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public int TRAIN_SEQ { get; set; }

        public int WAYSIDE_EQUIPMENT_SEQ { get; set; }

        public string OCC_NO { get; set; } = null!;

        public int? WAYSIDE_INSTALL_TYPE_ID { get; set; }

        public int? WAYSIDE_WORK_IND { get; set; }

        public int? WAYSIDE_LINKED_IND { get; set; }

        public decimal? WAYSIDE_SIGNAL_MILES { get; set; }

        public int? WAYSIDE_READINGS { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public WaysideEquipmentVm()
        {

        }


        public WaysideEquipmentVm(WAYSIDE_EQUIPMENT? db)
        {
            if (db == null) return;
            OCC_ID = db.OCC_ID;
            TRAIN_SEQ = db.TRAIN_SEQ;
            WAYSIDE_EQUIPMENT_SEQ = db.WAYSIDE_EQUIPMENT_SEQ;
            OCC_NO = db.OCC_NO;
            WAYSIDE_INSTALL_TYPE_ID = db.WAYSIDE_INSTALL_TYPE_ID;
            WAYSIDE_WORK_IND = db.WAYSIDE_WORK_IND;
            WAYSIDE_LINKED_IND = db.WAYSIDE_LINKED_IND;
            WAYSIDE_SIGNAL_MILES = db.WAYSIDE_SIGNAL_MILES;
            WAYSIDE_READINGS = db.WAYSIDE_READINGS;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;

        }

        public WAYSIDE_EQUIPMENT ToEntity(WAYSIDE_EQUIPMENT? db = null)
        {
            db = db ?? new WAYSIDE_EQUIPMENT();

            db.OCC_ID = OCC_ID;
            db.TRAIN_SEQ = TRAIN_SEQ;
            db.WAYSIDE_EQUIPMENT_SEQ = WAYSIDE_EQUIPMENT_SEQ;
            db.OCC_NO = OCC_NO;
            db.WAYSIDE_INSTALL_TYPE_ID = WAYSIDE_INSTALL_TYPE_ID;
            db.WAYSIDE_WORK_IND = WAYSIDE_WORK_IND;
            db.WAYSIDE_LINKED_IND = WAYSIDE_LINKED_IND;
            db.WAYSIDE_SIGNAL_MILES = WAYSIDE_SIGNAL_MILES;
            db.WAYSIDE_READINGS = WAYSIDE_READINGS;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return db;
        }

    }
}

using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class EmergencyEquipmentVm
    {
        #region properties

        public int OccId { get; set; }

        public int TrainSeq { get; set; }

        public int RsInitialSeq { get; set; }

        public int EmergencyEquipmentSeq { get; set; }

        public string OccNo { get; set; } = null!;

        public string RsInitialNo { get; set; } = null!;

        public int? EquipmentEffectiveInd { get; set; }

        public int? EmergencyEquipmentId { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }

        #endregion
        public EmergencyEquipmentVm()
        {

        }


        public EmergencyEquipmentVm(EMERGENCY_EQUIPMENT? db)
        {
            if (db == null) return;

            OccId = db.OCC_ID;
            TrainSeq = db.TRAIN_SEQ;
            RsInitialSeq = db.RS_INITIAL_SEQ;
            EmergencyEquipmentSeq = db.EMERGENCY_EQUIPMENT_SEQ;
            OccNo = db.OCC_NO;
            RsInitialNo = db.RS_INITIAL_NO;
            EquipmentEffectiveInd = db.EQUIPMENT_EFFECTIVE_IND;
            EmergencyEquipmentId = db.EMERGENCY_EQUIPMENT_ID;
            LastUpdateUser = db.LAST_UPDATE_USER;
            LastUpdateDt = db.LAST_UPDATE_DT;

        }

        public EMERGENCY_EQUIPMENT ToEntity(EMERGENCY_EQUIPMENT? db = null)
        {
            db = db ?? new EMERGENCY_EQUIPMENT();

            db.OCC_ID = OccId;
            db.TRAIN_SEQ = TrainSeq;
            db.RS_INITIAL_SEQ = RsInitialSeq;
            db.EMERGENCY_EQUIPMENT_SEQ = EmergencyEquipmentSeq;
            db.OCC_NO = OccNo;
            db.RS_INITIAL_NO = RsInitialNo;
            db.EQUIPMENT_EFFECTIVE_IND = EquipmentEffectiveInd;
            db.EMERGENCY_EQUIPMENT_ID = EmergencyEquipmentId;
            db.LAST_UPDATE_USER = LastUpdateUser;
            db.LAST_UPDATE_DT = LastUpdateDt;

            return db;
        }

    }
}

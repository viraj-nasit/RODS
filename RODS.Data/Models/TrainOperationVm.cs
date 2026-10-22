using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class TrainOperationVm
    {
        #region properties
        public int OccId { get; set; }

        public int TrainSeq { get; set; }

        public string OccNo { get; set; } = null!;

        public int? MaxSubdSpeed { get; set; }

        public int? ApproxTrainSpeed { get; set; }

        public int? Tso { get; set; }

        public int? Pso { get; set; }

        public int? EquipmentRestriction { get; set; }

        public int? Dgs { get; set; }

        public int? SignalInd { get; set; }

        public int? MiscInd { get; set; }

        public int? EventRecorderInd { get; set; }

        public int? RecorderWorkInd { get; set; }

        public int? RecorderDownloadedInd { get; set; }

        public int? CommunicationRecordedInd { get; set; }

        public int? WhistleSoundedInd { get; set; }

        public int? TrainControlId { get; set; }

        public int? MainTrackAuthorizationId { get; set; }

        public int? MovementControlTypeId { get; set; }

        public int? CrewOriginId { get; set; }

        public int? CrewDestinationId { get; set; }

        public int? MotivePowerControlId { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }

        #endregion
        public TrainOperationVm()
        {

        }


        public TrainOperationVm(TRAIN_OPERATION? db)
        {
            if (db == null) return;
            OccId = db.OCC_ID;
            TrainSeq = db.TRAIN_SEQ;
            OccNo = db.OCC_NO;
            MaxSubdSpeed = db.MAX_SUBD_SPEED;
            ApproxTrainSpeed = db.APPROX_TRAIN_SPEED;
            Tso = db.TSO;
            Pso = db.PSO;
            EquipmentRestriction = db.EQUIPMENT_RESTRICTION;
            Dgs = db.DGS;
            SignalInd = db.SIGNAL_IND;
            MiscInd = db.MISC_IND;
            EventRecorderInd = db.EVENT_RECORDER_IND;
            RecorderWorkInd = db.RECORDER_WORK_IND;
            RecorderDownloadedInd = db.RECORDER_DOWNLOADED_IND;
            CommunicationRecordedInd = db.COMMUNICATION_RECORDED_IND;
            WhistleSoundedInd = db.WHISTLE_SOUNDED_IND;
            TrainControlId = db.TRAIN_CONTROL_ID;
            MainTrackAuthorizationId = db.MAIN_TRACK_AUTHORIZATION_ID;
            MovementControlTypeId = db.MOVEMENT_CONTROL_TYPE_ID;
            CrewOriginId = db.CREW_ORIGIN_ID;
            CrewDestinationId = db.CREW_DESTINATION_ID;
            MotivePowerControlId = db.MOTIVE_POWER_CONTROL_ID;
            LastUpdateUser = db.LAST_UPDATE_USER;
            LastUpdateDt = db.LAST_UPDATE_DT;

        }

        public TRAIN_OPERATION ToEntity(TRAIN_OPERATION? db = null)
        {
            db = db ?? new TRAIN_OPERATION();

            db.OCC_ID = OccId;
            db.TRAIN_SEQ = TrainSeq;
            db.OCC_NO = OccNo;
            db.MAX_SUBD_SPEED = MaxSubdSpeed;
            db.APPROX_TRAIN_SPEED = ApproxTrainSpeed;
            db.TSO = Tso;
            db.PSO = Pso;
            db.EQUIPMENT_RESTRICTION = EquipmentRestriction;
            db.DGS = Dgs;
            db.SIGNAL_IND = SignalInd;
            db.MISC_IND = MiscInd;
            db.EVENT_RECORDER_IND = EventRecorderInd;
            db.RECORDER_WORK_IND = RecorderWorkInd;
            db.RECORDER_DOWNLOADED_IND = RecorderDownloadedInd;
            db.COMMUNICATION_RECORDED_IND = CommunicationRecordedInd;
            db.WHISTLE_SOUNDED_IND = WhistleSoundedInd;
            db.TRAIN_CONTROL_ID = TrainControlId;
            db.MAIN_TRACK_AUTHORIZATION_ID = MainTrackAuthorizationId;
            db.MOVEMENT_CONTROL_TYPE_ID = MovementControlTypeId;
            db.CREW_ORIGIN_ID = CrewOriginId;
            db.CREW_DESTINATION_ID = CrewDestinationId;
            db.MOTIVE_POWER_CONTROL_ID = MotivePowerControlId;
            db.LAST_UPDATE_USER = LastUpdateUser;
            db.LAST_UPDATE_DT = LastUpdateDt;

            return db;
        }

    }
}

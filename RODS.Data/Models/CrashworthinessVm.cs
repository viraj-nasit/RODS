using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class CrashworthinessVm
    {
        #region properties

        public int OCC_ID { get; set; }

        public int TRAIN_SEQ { get; set; }

        public int RS_INITIAL_SEQ { get; set; }

        public string OCC_NO { get; set; } = null!;

        public string RS_INITIAL_NO { get; set; } = null!;

        public int? NO_PERSONS_EVAC { get; set; }

        public int? CONSTRUCTION_MATERIAL_ID { get; set; }

        public int? DAMAGE_LOCATION_ID { get; set; }

        public string? DAMAGE_DETAILS { get; set; }

        public int? RS_OVERTURNED { get; set; }

        public int? RS_CLIMBED { get; set; }

        public int? RS_LEANED { get; set; }

        public int? RS_SLID { get; set; }

        public int? RS_DESTROYED { get; set; }

        public int? VOLUME_DECREASED_PCT { get; set; }

        public int? RS_UPRIGHT { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        public string? EVACUATION_DETAILS { get; set; }

        #endregion
        public CrashworthinessVm()
        {

        }


        public CrashworthinessVm(CRASHWORTHINESS? db)
        {
            if (db == null) return;

            OCC_ID = db.OCC_ID;
            TRAIN_SEQ = db.TRAIN_SEQ;
            RS_INITIAL_SEQ = db.RS_INITIAL_SEQ;
            OCC_NO = db.OCC_NO;
            RS_INITIAL_NO = db.RS_INITIAL_NO;
            NO_PERSONS_EVAC = db.NO_PERSONS_EVAC;
            CONSTRUCTION_MATERIAL_ID = db.CONSTRUCTION_MATERIAL_ID;
            DAMAGE_LOCATION_ID = db.DAMAGE_LOCATION_ID;
            DAMAGE_DETAILS = db.DAMAGE_DETAILS;
            RS_OVERTURNED = db.RS_OVERTURNED;
            RS_CLIMBED = db.RS_CLIMBED;
            RS_LEANED = db.RS_LEANED;
            RS_SLID = db.RS_SLID;
            RS_DESTROYED = db.RS_DESTROYED;
            VOLUME_DECREASED_PCT = db.VOLUME_DECREASED_PCT;
            RS_UPRIGHT = db.RS_UPRIGHT;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;
            EVACUATION_DETAILS = db.EVACUATION_DETAILS;

        }

        public CRASHWORTHINESS ToEntity(CRASHWORTHINESS? db = null)
        {
            db = db ?? new CRASHWORTHINESS();

            db.OCC_ID = OCC_ID;
            db.TRAIN_SEQ = TRAIN_SEQ;
            db.RS_INITIAL_SEQ = RS_INITIAL_SEQ;
            db.OCC_NO = OCC_NO;
            db.RS_INITIAL_NO = RS_INITIAL_NO;
            db.NO_PERSONS_EVAC = NO_PERSONS_EVAC;
            db.CONSTRUCTION_MATERIAL_ID = CONSTRUCTION_MATERIAL_ID;
            db.DAMAGE_LOCATION_ID = DAMAGE_LOCATION_ID;
            db.DAMAGE_DETAILS = DAMAGE_DETAILS;
            db.RS_OVERTURNED = RS_OVERTURNED;
            db.RS_CLIMBED = RS_CLIMBED;
            db.RS_LEANED = RS_LEANED;
            db.RS_SLID = RS_SLID;
            db.RS_DESTROYED = RS_DESTROYED;
            db.VOLUME_DECREASED_PCT = VOLUME_DECREASED_PCT;
            db.RS_UPRIGHT = RS_UPRIGHT;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;
            db.EVACUATION_DETAILS = EVACUATION_DETAILS;

            return db;
        }

    }
}

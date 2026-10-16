using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class TrackVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public string OCC_NO { get; set; } = null!;

        public string? TRACK_NO_NAME { get; set; }

        public int? NO_TRACKS_INVOLVED { get; set; }

        public int? TRACK_TYPE_ID { get; set; }

        public int? YARD_TYPE_ID { get; set; }

        public int? YARD_NAME_ID { get; set; }

        public int? YARD_OWNER_ID { get; set; }

        public int? TRACK_OWNER_ID { get; set; }

        public decimal? SPUR_MILEAGE { get; set; }

        public int? TRACK_INSPECT_IND { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public TrackVm()
        {

        }


        public TrackVm(TRACK? db)
        {
            if (db == null) return;
            OCC_ID = db.OCC_ID;
            OCC_NO = db.OCC_NO;
            TRACK_NO_NAME = db.TRACK_NO_NAME;
            NO_TRACKS_INVOLVED = db.NO_TRACKS_INVOLVED;
            TRACK_TYPE_ID = db.TRACK_TYPE_ID;
            YARD_TYPE_ID = db.YARD_TYPE_ID;
            YARD_NAME_ID = db.YARD_NAME_ID;
            YARD_OWNER_ID = db.YARD_OWNER_ID;
            TRACK_OWNER_ID = db.TRACK_OWNER_ID;
            SPUR_MILEAGE = db.SPUR_MILEAGE;
            TRACK_INSPECT_IND = db.TRACK_INSPECT_IND;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;

        }

        public TRACK ToEntity(TRACK? db = null)
        {
            db = db ?? new TRACK();

            db.OCC_ID = OCC_ID;
            db.OCC_NO = OCC_NO;
            db.TRACK_NO_NAME = TRACK_NO_NAME;
            db.NO_TRACKS_INVOLVED = NO_TRACKS_INVOLVED;
            db.TRACK_TYPE_ID = TRACK_TYPE_ID;
            db.YARD_TYPE_ID = YARD_TYPE_ID;
            db.YARD_NAME_ID = YARD_NAME_ID;
            db.YARD_OWNER_ID = YARD_OWNER_ID;
            db.TRACK_OWNER_ID = TRACK_OWNER_ID;
            db.SPUR_MILEAGE = SPUR_MILEAGE;
            db.TRACK_INSPECT_IND = TRACK_INSPECT_IND;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return db;
        }

    }
}

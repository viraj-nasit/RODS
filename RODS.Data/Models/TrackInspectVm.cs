using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class TrackInspectVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public int TRACK_INSPECT_SEQ { get; set; }

        public string OCC_NO { get; set; } = null!;

        public int? TRACK_INSPECT_TYPE_ID { get; set; }

        public DateTime? TRACK_INSPECT_DT { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public TrackInspectVm()
        {

        }


        public TrackInspectVm(TRACK_INSPECT? db)
        {
            if (db == null) return;
            OCC_ID = db.OCC_ID;
            TRACK_INSPECT_SEQ = db.TRACK_INSPECT_SEQ;
            OCC_NO = db.OCC_NO;
            TRACK_INSPECT_TYPE_ID = db.TRACK_INSPECT_TYPE_ID;
            TRACK_INSPECT_DT = db.TRACK_INSPECT_DT;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;

        }

        public TRACK_INSPECT ToEntity(TRACK_INSPECT? db = null)
        {
            db = db ?? new TRACK_INSPECT();

            db.OCC_ID = OCC_ID;
            db.TRACK_INSPECT_SEQ = TRACK_INSPECT_SEQ;
            db.OCC_NO = OCC_NO;
            db.TRACK_INSPECT_TYPE_ID = TRACK_INSPECT_TYPE_ID;
            db.TRACK_INSPECT_DT = TRACK_INSPECT_DT;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return db;
        }

    }
}

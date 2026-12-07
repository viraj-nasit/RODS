using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class SignalVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public int TRAIN_SEQ { get; set; }

        public string OCC_NO { get; set; } = null!;

        [StringLength(510)]
        public string? SIGNAL_NO { get; set; }

        public int? SIGNAL_TYPE_ID { get; set; }

        public int? SIGNAL_WORK_IND { get; set; }

        public int? SIGNAL_OBSTRUCT_IND { get; set; }

        public int? SIGNAL_APPLICATION_ID { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public SignalVm()
        {

        }


        public SignalVm(SIGNAL? db)
        {
            if (db == null) return;
            OCC_ID = db.OCC_ID;
            TRAIN_SEQ = db.TRAIN_SEQ;
            OCC_NO = db.OCC_NO;
            SIGNAL_NO = db.SIGNAL_NO;
            SIGNAL_TYPE_ID = db.SIGNAL_TYPE_ID;
            SIGNAL_WORK_IND = db.SIGNAL_WORK_IND;
            SIGNAL_OBSTRUCT_IND = db.SIGNAL_OBSTRUCT_IND;
            SIGNAL_APPLICATION_ID = db.SIGNAL_APPLICATION_ID;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;

        }

        public SIGNAL ToEntity(SIGNAL? db = null)
        {
            db = db ?? new SIGNAL();

            db.OCC_ID = OCC_ID;
            db.TRAIN_SEQ = TRAIN_SEQ;
            db.OCC_NO = OCC_NO;
            db.SIGNAL_NO = SIGNAL_NO;
            db.SIGNAL_TYPE_ID = SIGNAL_TYPE_ID;
            db.SIGNAL_WORK_IND = SIGNAL_WORK_IND;
            db.SIGNAL_OBSTRUCT_IND = SIGNAL_OBSTRUCT_IND;
            db.SIGNAL_APPLICATION_ID = SIGNAL_APPLICATION_ID;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return db;
        }

    }
}

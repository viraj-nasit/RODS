using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class TiePlateVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public string OCC_NO { get; set; } = null!;

        public int? TIE_PLATE_TYPE_ID { get; set; }

        public int? TIE_PLATE_SIZE { get; set; }

        public int? TRACK_FASTENER_TYPE_ID { get; set; }

        public int? NO_FASTENERS_PER_TIE { get; set; }

        public int? TIE_MATERIAL_TYPE_ID { get; set; }

        public string? TIE_SIZE_IN { get; set; }

        public int? NO_TIES_PER_100FT { get; set; }

        public int? TURNOUT_NO { get; set; }

        public int? TURNOUT_DIR_ID { get; set; }

        public int? RAIL_WT { get; set; }

        public DateTime? TURNOUT_INSTALL_DT { get; set; }

        public int? TURNOUT_SWITCH_TYPE_ID { get; set; }

        public int? SWITCH_POSITION_ID { get; set; }

        public int? SWITCH_DIR_ID { get; set; }

        public int? FROG_TYPE_ID { get; set; }

        public int? GUARD_RAIL_GAUGE { get; set; }

        public decimal? TIE_PLATE_SIZE_VALUE { get; set; }
        public decimal? GUARD_RAIL_GAUGE_VALUE { get; set; }
        public decimal? RAIL_WT_VALUE { get; set; }
        public string? TURNOUT_NO_TEXT { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public TiePlateVm()
        {

        }


        public TiePlateVm(TIE_PLATE? db)
        {
            if (db == null) return;
            OCC_ID = db.OCC_ID;
            OCC_NO = db.OCC_NO;
            TIE_PLATE_TYPE_ID = db.TIE_PLATE_TYPE_ID;
            TIE_PLATE_SIZE = db.TIE_PLATE_SIZE;
            TRACK_FASTENER_TYPE_ID = db.TRACK_FASTENER_TYPE_ID;
            NO_FASTENERS_PER_TIE = db.NO_FASTENERS_PER_TIE;
            TIE_MATERIAL_TYPE_ID = db.TIE_MATERIAL_TYPE_ID;
            TIE_SIZE_IN = db.TIE_SIZE_IN;
            NO_TIES_PER_100FT = db.NO_TIES_PER_100FT;
            TURNOUT_NO = db.TURNOUT_NO;
            TURNOUT_DIR_ID = db.TURNOUT_DIR_ID;
            RAIL_WT = db.RAIL_WT;
            TURNOUT_INSTALL_DT = db.TURNOUT_INSTALL_DT;
            TURNOUT_SWITCH_TYPE_ID = db.TURNOUT_SWITCH_TYPE_ID;
            SWITCH_POSITION_ID = db.SWITCH_POSITION_ID;
            SWITCH_DIR_ID = db.SWITCH_DIR_ID;
            FROG_TYPE_ID = db.FROG_TYPE_ID;
            GUARD_RAIL_GAUGE = db.GUARD_RAIL_GAUGE;
            TIE_PLATE_SIZE_VALUE = db.TiePlateSizeValue;
            GUARD_RAIL_GAUGE_VALUE = db.GuardRailGaugeValue;
            RAIL_WT_VALUE = db.RailWeightValue;
            TURNOUT_NO_TEXT = db.TurnoutNumberText;
            LAST_UPDATE_USER = db.LAST_UPDATE_USER;
            LAST_UPDATE_DT = db.LAST_UPDATE_DT;

        }

        public TIE_PLATE ToEntity(TIE_PLATE? db = null)
        {
            db = db ?? new TIE_PLATE();

            db.OCC_ID = OCC_ID;
            db.OCC_NO = OCC_NO;
            db.TIE_PLATE_TYPE_ID = TIE_PLATE_TYPE_ID;
            db.TIE_PLATE_SIZE = TIE_PLATE_SIZE;
            db.TRACK_FASTENER_TYPE_ID = TRACK_FASTENER_TYPE_ID;
            db.NO_FASTENERS_PER_TIE = NO_FASTENERS_PER_TIE;
            db.TIE_MATERIAL_TYPE_ID = TIE_MATERIAL_TYPE_ID;
            db.TIE_SIZE_IN = TIE_SIZE_IN;
            db.NO_TIES_PER_100FT = NO_TIES_PER_100FT;
            db.TURNOUT_NO = TURNOUT_NO;
            db.TURNOUT_DIR_ID = TURNOUT_DIR_ID;
            db.RAIL_WT = RAIL_WT;
            db.TURNOUT_INSTALL_DT = TURNOUT_INSTALL_DT;
            db.TURNOUT_SWITCH_TYPE_ID = TURNOUT_SWITCH_TYPE_ID;
            db.SWITCH_POSITION_ID = SWITCH_POSITION_ID;
            db.SWITCH_DIR_ID = SWITCH_DIR_ID;
            db.FROG_TYPE_ID = FROG_TYPE_ID;
            db.GUARD_RAIL_GAUGE = GUARD_RAIL_GAUGE;
            db.TIE_PLATE_SIZE_VALUE = TIE_PLATE_SIZE_VALUE;
            db.TIE_PLATE_SIZE_SOURCE = TIE_PLATE_SIZE;
            db.GUARD_RAIL_GAUGE_VALUE = GUARD_RAIL_GAUGE_VALUE;
            db.GUARD_RAIL_GAUGE_SOURCE = GUARD_RAIL_GAUGE;
            db.RAIL_WT_VALUE = RAIL_WT_VALUE;
            db.RAIL_WT_SOURCE = RAIL_WT;
            db.TURNOUT_NO_TEXT = TURNOUT_NO_TEXT;
            db.TURNOUT_NO_SOURCE = TURNOUT_NO;
            db.LAST_UPDATE_USER = LAST_UPDATE_USER;
            db.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return db;
        }

    }
}

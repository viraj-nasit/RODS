using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class RailVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public string OCC_NO { get; set; } = null!;

        public int? RAIL_WT { get; set; }

        public int? RAIL_TYPE_ID { get; set; }

        public int? RAIL_INSTALLED_ID { get; set; }

        public DateTime? RAIL_INSTALLED_DT { get; set; }

        public int? RAIL_MANUFACTURER_ID { get; set; }

        public DateTime? RAIL_MANUFACTURED_DT { get; set; }

        public int? METALLURGY_ID { get; set; }

        public int? RAIL_INSTALL_TEMP_C { get; set; }

        public int? RAIL_DESTRESSED_IND { get; set; }

        public int? RAIL_THERM_ADJ_IND { get; set; }

        public int? RAIL_THERM_TEMP { get; set; }

        public int? INTERNAL_RAIL_DEFECTS_IND { get; set; }

        public int? DEFECTS_KNOWN_IND { get; set; }

        public DateTime? DEFECTS_KNOWN_DT { get; set; }

        public int? FLANGE_WEAR_MM { get; set; }

        public int? HEAD_WEAR_MM { get; set; }

        public int? OLD_BREAK_PCT { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public RailVm()
        {

        }


        public RailVm(RAIL? rDB)
        {
            if (rDB == null) return;

            OCC_ID = rDB.OCC_ID;
            OCC_NO = rDB.OCC_NO;
            RAIL_WT = rDB.RAIL_WT;
            RAIL_TYPE_ID = rDB.RAIL_TYPE_ID;
            RAIL_INSTALLED_ID = rDB.RAIL_INSTALLED_ID;
            RAIL_INSTALLED_DT = rDB.RAIL_INSTALLED_DT;
            RAIL_MANUFACTURER_ID = rDB.RAIL_MANUFACTURER_ID;
            RAIL_MANUFACTURED_DT = rDB.RAIL_MANUFACTURED_DT;
            METALLURGY_ID = rDB.METALLURGY_ID;
            RAIL_INSTALL_TEMP_C = rDB.RAIL_INSTALL_TEMP_C;
            RAIL_DESTRESSED_IND = rDB.RAIL_DESTRESSED_IND;
            RAIL_THERM_ADJ_IND = rDB.RAIL_THERM_ADJ_IND;
            RAIL_THERM_TEMP = rDB.RAIL_THERM_TEMP;
            INTERNAL_RAIL_DEFECTS_IND = rDB.INTERNAL_RAIL_DEFECTS_IND;
            DEFECTS_KNOWN_IND = rDB.DEFECTS_KNOWN_IND;
            DEFECTS_KNOWN_DT = rDB.DEFECTS_KNOWN_DT;
            FLANGE_WEAR_MM = rDB.FLANGE_WEAR_MM;
            HEAD_WEAR_MM = rDB.HEAD_WEAR_MM;
            OLD_BREAK_PCT = rDB.OLD_BREAK_PCT;
            LAST_UPDATE_USER = rDB.LAST_UPDATE_USER;
            LAST_UPDATE_DT = rDB.LAST_UPDATE_DT;
        }

        public RAIL ToEntity(RAIL? rDB = null)
        {
            rDB = rDB ?? new RAIL();

            rDB.OCC_ID = OCC_ID;

            rDB.OCC_NO = OCC_NO;

            rDB.RAIL_WT = RAIL_WT;

            rDB.RAIL_TYPE_ID = RAIL_TYPE_ID;

            rDB.RAIL_INSTALLED_ID = RAIL_INSTALLED_ID;

            rDB.RAIL_INSTALLED_DT = RAIL_INSTALLED_DT;

            rDB.RAIL_MANUFACTURER_ID = RAIL_MANUFACTURER_ID;

            rDB.RAIL_MANUFACTURED_DT = RAIL_MANUFACTURED_DT;

            rDB.METALLURGY_ID = METALLURGY_ID;

            rDB.RAIL_INSTALL_TEMP_C = RAIL_INSTALL_TEMP_C;

            rDB.RAIL_DESTRESSED_IND = RAIL_DESTRESSED_IND;

            rDB.RAIL_THERM_ADJ_IND = RAIL_THERM_ADJ_IND;

            rDB.RAIL_THERM_TEMP = RAIL_THERM_TEMP;

            rDB.INTERNAL_RAIL_DEFECTS_IND = INTERNAL_RAIL_DEFECTS_IND;

            rDB.DEFECTS_KNOWN_IND = DEFECTS_KNOWN_IND;

            rDB.DEFECTS_KNOWN_DT = DEFECTS_KNOWN_DT;

            rDB.FLANGE_WEAR_MM = FLANGE_WEAR_MM;

            rDB.HEAD_WEAR_MM = HEAD_WEAR_MM;

            rDB.OLD_BREAK_PCT = OLD_BREAK_PCT;

            rDB.LAST_UPDATE_USER = LAST_UPDATE_USER;

            rDB.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return rDB;
        }

    }
}

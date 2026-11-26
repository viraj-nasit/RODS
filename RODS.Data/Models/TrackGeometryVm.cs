using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using TSB.RODS.Data;

namespace TSB.RODS.Data.Models
{
    public class TrackGeometryVm
    {
        #region properties
        public int OCC_ID { get; set; }

        public string OCC_NO { get; set; } = null!;

        public int? CURVATURE_ID { get; set; }

        public int? CURVATURE_DEGREE { get; set; }

        public int? CURVATURE_DIR_ID { get; set; }

        public int? TRACK_GRADIENT_ID { get; set; }

        public decimal? TRACK_GRADE_PCT { get; set; }

        public int? BALLAST_TYPE_ID { get; set; }

        public int? CRIB_DEPTH { get; set; }

        public int? SHOULDER_WIDTH { get; set; }

        public int? GRADATION_SIZE { get; set; }

        public int? SUBGRADE_TYPE_ID { get; set; }

        public int? STRUCTURE_TYPE_ID { get; set; }

        public decimal? CURVATURE_DEGREE_VALUE { get; set; }
        public decimal? TRACK_GRADE_PCT_VALUE { get; set; }
        public decimal? CRIB_DEPTH_VALUE { get; set; }
        public decimal? SHOULDER_WIDTH_VALUE { get; set; }
        public decimal? GRADATION_SIZE_VALUE { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }

        #endregion
        public TrackGeometryVm()
        {

        }


        public TrackGeometryVm(TRACK_GEOMETRY? tgDB)
        {
            if (tgDB == null) return;

            OCC_ID = tgDB.OCC_ID;
            OCC_NO = tgDB.OCC_NO;
            CURVATURE_ID = tgDB.CURVATURE_ID;
            CURVATURE_DEGREE = tgDB.CURVATURE_DEGREE;
            CURVATURE_DIR_ID = tgDB.CURVATURE_DIR_ID;
            TRACK_GRADIENT_ID = tgDB.TRACK_GRADIENT_ID;
            TRACK_GRADE_PCT = tgDB.TRACK_GRADE_PCT;
            BALLAST_TYPE_ID = tgDB.BALLAST_TYPE_ID;
            CRIB_DEPTH = tgDB.CRIB_DEPTH;
            SHOULDER_WIDTH = tgDB.SHOULDER_WIDTH;
            GRADATION_SIZE = tgDB.GRADATION_SIZE;
            SUBGRADE_TYPE_ID = tgDB.SUBGRADE_TYPE_ID;
            STRUCTURE_TYPE_ID = tgDB.STRUCTURE_TYPE_ID;
            CURVATURE_DEGREE_VALUE = tgDB.CurvatureDegreeValue;
            TRACK_GRADE_PCT_VALUE = tgDB.TrackGradeValue;
            CRIB_DEPTH_VALUE = tgDB.CribDepthValue;
            SHOULDER_WIDTH_VALUE = tgDB.ShoulderWidthValue;
            GRADATION_SIZE_VALUE = tgDB.GradationSizeValue;
            LAST_UPDATE_USER = tgDB.LAST_UPDATE_USER;
            LAST_UPDATE_DT = tgDB.LAST_UPDATE_DT;
        }

        public TRACK_GEOMETRY ToEntity(TRACK_GEOMETRY? tgDB = null)
        {
            tgDB = tgDB ?? new TRACK_GEOMETRY();

            tgDB.OCC_ID = OCC_ID;
            tgDB.OCC_NO = OCC_NO;
            tgDB.CURVATURE_ID = CURVATURE_ID;
            tgDB.CURVATURE_DEGREE = CURVATURE_DEGREE;
            tgDB.CURVATURE_DIR_ID = CURVATURE_DIR_ID;
            tgDB.TRACK_GRADIENT_ID = TRACK_GRADIENT_ID;
            tgDB.TRACK_GRADE_PCT = TRACK_GRADE_PCT;
            tgDB.BALLAST_TYPE_ID = BALLAST_TYPE_ID;
            tgDB.CRIB_DEPTH = CRIB_DEPTH;
            tgDB.SHOULDER_WIDTH = SHOULDER_WIDTH;
            tgDB.GRADATION_SIZE = GRADATION_SIZE;
            tgDB.SUBGRADE_TYPE_ID = SUBGRADE_TYPE_ID;
            tgDB.STRUCTURE_TYPE_ID = STRUCTURE_TYPE_ID;
            tgDB.CURVATURE_DEGREE_VALUE = CURVATURE_DEGREE_VALUE;
            tgDB.CURVATURE_DEGREE_SOURCE = CURVATURE_DEGREE;
            tgDB.TRACK_GRADE_PCT_VALUE = TRACK_GRADE_PCT_VALUE;
            tgDB.TRACK_GRADE_PCT_SOURCE = TRACK_GRADE_PCT;
            tgDB.CRIB_DEPTH_VALUE = CRIB_DEPTH_VALUE;
            tgDB.CRIB_DEPTH_SOURCE = CRIB_DEPTH;
            tgDB.SHOULDER_WIDTH_VALUE = SHOULDER_WIDTH_VALUE;
            tgDB.SHOULDER_WIDTH_SOURCE = SHOULDER_WIDTH;
            tgDB.GRADATION_SIZE_VALUE = GRADATION_SIZE_VALUE;
            tgDB.GRADATION_SIZE_SOURCE = GRADATION_SIZE;
            tgDB.LAST_UPDATE_USER = LAST_UPDATE_USER;
            tgDB.LAST_UPDATE_DT = LAST_UPDATE_DT;

            return tgDB;
        }

    }
}

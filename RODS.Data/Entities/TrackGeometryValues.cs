using System.ComponentModel.DataAnnotations.Schema;

namespace TSB.RODS.Data;

public partial class TRACK_GEOMETRY
{
    [Column(TypeName = "decimal(4,2)")]
    public decimal? CURVATURE_DEGREE_VALUE { get; set; }
    public int? CURVATURE_DEGREE_SOURCE { get; set; }
    [Column(TypeName = "decimal(4,2)")]
    public decimal? TRACK_GRADE_PCT_VALUE { get; set; }
    [Column(TypeName = "decimal(3,1)")]
    public decimal? TRACK_GRADE_PCT_SOURCE { get; set; }
    [Column(TypeName = "decimal(4,2)")]
    public decimal? CRIB_DEPTH_VALUE { get; set; }
    public int? CRIB_DEPTH_SOURCE { get; set; }
    [Column(TypeName = "decimal(4,2)")]
    public decimal? SHOULDER_WIDTH_VALUE { get; set; }
    public int? SHOULDER_WIDTH_SOURCE { get; set; }
    [Column(TypeName = "decimal(4,2)")]
    public decimal? GRADATION_SIZE_VALUE { get; set; }
    public int? GRADATION_SIZE_SOURCE { get; set; }

    [NotMapped]
    public decimal? CurvatureDegreeValue => CURVATURE_DEGREE_VALUE.HasValue && CURVATURE_DEGREE_SOURCE == CURVATURE_DEGREE
        ? CURVATURE_DEGREE_VALUE : CURVATURE_DEGREE;
    [NotMapped]
    public decimal? TrackGradeValue => TRACK_GRADE_PCT_VALUE.HasValue && TRACK_GRADE_PCT_SOURCE == TRACK_GRADE_PCT
        ? TRACK_GRADE_PCT_VALUE : TRACK_GRADE_PCT;
    [NotMapped]
    public decimal? CribDepthValue => CRIB_DEPTH_VALUE.HasValue && CRIB_DEPTH_SOURCE == CRIB_DEPTH
        ? CRIB_DEPTH_VALUE : CRIB_DEPTH;
    [NotMapped]
    public decimal? ShoulderWidthValue => SHOULDER_WIDTH_VALUE.HasValue && SHOULDER_WIDTH_SOURCE == SHOULDER_WIDTH
        ? SHOULDER_WIDTH_VALUE : SHOULDER_WIDTH;
    [NotMapped]
    public decimal? GradationSizeValue => GRADATION_SIZE_VALUE.HasValue && GRADATION_SIZE_SOURCE == GRADATION_SIZE
        ? GRADATION_SIZE_VALUE : GRADATION_SIZE;
}

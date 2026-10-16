using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class TRACK_GEOMETRY
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? CURVATURE_ID { get; set; }

    public int? CURVATURE_DEGREE { get; set; }

    public int? CURVATURE_DIR_ID { get; set; }

    public int? TRACK_GRADIENT_ID { get; set; }

    [Column(TypeName = "decimal(3, 1)")]
    public decimal? TRACK_GRADE_PCT { get; set; }

    public int? BALLAST_TYPE_ID { get; set; }

    public int? CRIB_DEPTH { get; set; }

    public int? SHOULDER_WIDTH { get; set; }

    public int? GRADATION_SIZE { get; set; }

    public int? SUBGRADE_TYPE_ID { get; set; }

    public int? STRUCTURE_TYPE_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("BALLAST_TYPE_ID")]
    [InverseProperty("TRACK_GEOMETRY")]
    public virtual BALLAST_TYPE_L? BALLAST_TYPE { get; set; }

    [ForeignKey("CURVATURE_ID")]
    [InverseProperty("TRACK_GEOMETRY")]
    public virtual CURVATURE_L? CURVATURE { get; set; }

    [ForeignKey("CURVATURE_DIR_ID")]
    [InverseProperty("TRACK_GEOMETRY")]
    public virtual CURVATURE_DIR_L? CURVATURE_DIR { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("TRACK_GEOMETRY")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [ForeignKey("STRUCTURE_TYPE_ID")]
    [InverseProperty("TRACK_GEOMETRY")]
    public virtual STRUCTURE_TYPE_L? STRUCTURE_TYPE { get; set; }

    [ForeignKey("SUBGRADE_TYPE_ID")]
    [InverseProperty("TRACK_GEOMETRY")]
    public virtual SUBGRADE_TYPE_L? SUBGRADE_TYPE { get; set; }

    [ForeignKey("TRACK_GRADIENT_ID")]
    [InverseProperty("TRACK_GEOMETRY")]
    public virtual TRACK_GRADIENT_L? TRACK_GRADIENT { get; set; }
}

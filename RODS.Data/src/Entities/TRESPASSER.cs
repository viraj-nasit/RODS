using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class TRESPASSER
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? NO_TRACKS { get; set; }

    public int? FENCE_IND { get; set; }

    public int? FENCE_CONDITION_ID { get; set; }

    public int? SIGN_IND { get; set; }

    public int? SIGN_CONDITION_ID { get; set; }

    public int? ENTRY_POINT_ID { get; set; }

    public int? VEHICLE_IND { get; set; }

    public int? VEHICLE_TYPE_ID { get; set; }

    [Column(TypeName = "decimal(3, 1)")]
    public decimal? NEAREST_XING_MILES { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("ENTRY_POINT_ID")]
    [InverseProperty("TRESPASSER")]
    public virtual ENTRY_POINT_L? ENTRY_POINT { get; set; }

    [ForeignKey("FENCE_CONDITION_ID")]
    [InverseProperty("TRESPASSER")]
    public virtual FENCE_CONDITION_L? FENCE_CONDITION { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("TRESPASSER")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [ForeignKey("SIGN_CONDITION_ID")]
    [InverseProperty("TRESPASSER")]
    public virtual SIGN_CONDITION_L? SIGN_CONDITION { get; set; }

    [ForeignKey("VEHICLE_TYPE_ID")]
    [InverseProperty("TRESPASSER")]
    public virtual VEHICLE_TYPE_L? VEHICLE_TYPE { get; set; }
}

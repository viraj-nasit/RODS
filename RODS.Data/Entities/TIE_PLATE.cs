using System;
using System.Collections.Generic;
using System.Globalization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class TIE_PLATE
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? TIE_PLATE_TYPE_ID { get; set; }

    public int? TIE_PLATE_SIZE { get; set; }

    public int? TRACK_FASTENER_TYPE_ID { get; set; }

    public int? NO_FASTENERS_PER_TIE { get; set; }

    public int? TIE_MATERIAL_TYPE_ID { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string? TIE_SIZE_IN { get; set; }

    public int? NO_TIES_PER_100FT { get; set; }

    public int? TURNOUT_NO { get; set; }

    public int? TURNOUT_DIR_ID { get; set; }

    public int? RAIL_WT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TURNOUT_INSTALL_DT { get; set; }

    public int? TURNOUT_SWITCH_TYPE_ID { get; set; }

    public int? SWITCH_POSITION_ID { get; set; }

    public int? SWITCH_DIR_ID { get; set; }

    public int? FROG_TYPE_ID { get; set; }

    public int? GUARD_RAIL_GAUGE { get; set; }

    // Preserve Legacy column types. Source values detect changes to individual original
    // fields without invalidating the other values after an unrelated Legacy edit.
    [Column(TypeName = "decimal(18,8)")]
    public decimal? TIE_PLATE_SIZE_VALUE { get; set; }
    public int? TIE_PLATE_SIZE_SOURCE { get; set; }

    [Column(TypeName = "decimal(18,8)")]
    public decimal? GUARD_RAIL_GAUGE_VALUE { get; set; }
    public int? GUARD_RAIL_GAUGE_SOURCE { get; set; }

    [Column(TypeName = "decimal(18,8)")]
    public decimal? RAIL_WT_VALUE { get; set; }
    public int? RAIL_WT_SOURCE { get; set; }

    [StringLength(20)]
    public string? TURNOUT_NO_TEXT { get; set; }
    public int? TURNOUT_NO_SOURCE { get; set; }

    [NotMapped]
    public decimal? TiePlateSizeValue => TIE_PLATE_SIZE_VALUE.HasValue && TIE_PLATE_SIZE_SOURCE == TIE_PLATE_SIZE
        ? TIE_PLATE_SIZE_VALUE : TIE_PLATE_SIZE;
    [NotMapped]
    public decimal? GuardRailGaugeValue => GUARD_RAIL_GAUGE_VALUE.HasValue && GUARD_RAIL_GAUGE_SOURCE == GUARD_RAIL_GAUGE
        ? GUARD_RAIL_GAUGE_VALUE : GUARD_RAIL_GAUGE;
    [NotMapped]
    public decimal? RailWeightValue => RAIL_WT_VALUE.HasValue && RAIL_WT_SOURCE == RAIL_WT
        ? RAIL_WT_VALUE : RAIL_WT;
    [NotMapped]
    public string? TurnoutNumberText => TURNOUT_NO_TEXT is not null && TURNOUT_NO_SOURCE == TURNOUT_NO
        ? TURNOUT_NO_TEXT : TURNOUT_NO?.ToString(CultureInfo.InvariantCulture);

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("FROG_TYPE_ID")]
    [InverseProperty("TIE_PLATE")]
    public virtual FROG_TYPE_L? FROG_TYPE { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("TIE_PLATE")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [ForeignKey("SWITCH_DIR_ID")]
    [InverseProperty("TIE_PLATE")]
    public virtual SWITCH_DIR_L? SWITCH_DIR { get; set; }

    [ForeignKey("SWITCH_POSITION_ID")]
    [InverseProperty("TIE_PLATE")]
    public virtual SWITCH_POSITION_L? SWITCH_POSITION { get; set; }

    [ForeignKey("TIE_MATERIAL_TYPE_ID")]
    [InverseProperty("TIE_PLATE")]
    public virtual TIE_MATERIAL_TYPE_L? TIE_MATERIAL_TYPE { get; set; }

    [ForeignKey("TIE_PLATE_TYPE_ID")]
    [InverseProperty("TIE_PLATE")]
    public virtual TIE_PLATE_TYPE_L? TIE_PLATE_TYPE { get; set; }

    [ForeignKey("TRACK_FASTENER_TYPE_ID")]
    [InverseProperty("TIE_PLATE")]
    public virtual TRACK_FASTENER_TYPE_L? TRACK_FASTENER_TYPE { get; set; }

    [ForeignKey("TURNOUT_DIR_ID")]
    [InverseProperty("TIE_PLATE")]
    public virtual TURNOUT_DIR_L? TURNOUT_DIR { get; set; }

    [ForeignKey("TURNOUT_SWITCH_TYPE_ID")]
    [InverseProperty("TIE_PLATE")]
    public virtual TURNOUT_SWITCH_TYPE_L? TURNOUT_SWITCH_TYPE { get; set; }
}

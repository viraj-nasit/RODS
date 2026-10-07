using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class RAIL
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? RAIL_WT { get; set; }

    public int? RAIL_TYPE_ID { get; set; }

    public int? RAIL_INSTALLED_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RAIL_INSTALLED_DT { get; set; }

    public int? RAIL_MANUFACTURER_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RAIL_MANUFACTURED_DT { get; set; }

    public int? METALLURGY_ID { get; set; }

    public int? RAIL_INSTALL_TEMP_C { get; set; }

    public int? RAIL_DESTRESSED_IND { get; set; }

    public int? RAIL_THERM_ADJ_IND { get; set; }

    public int? RAIL_THERM_TEMP { get; set; }

    public int? INTERNAL_RAIL_DEFECTS_IND { get; set; }

    public int? DEFECTS_KNOWN_IND { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DEFECTS_KNOWN_DT { get; set; }

    public int? FLANGE_WEAR_MM { get; set; }

    public int? HEAD_WEAR_MM { get; set; }

    public int? OLD_BREAK_PCT { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("METALLURGY_ID")]
    [InverseProperty("RAIL")]
    public virtual METALLURGY_L? METALLURGY { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("RAIL")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [ForeignKey("RAIL_INSTALLED_ID")]
    [InverseProperty("RAIL")]
    public virtual RAIL_INSTALLED_L? RAIL_INSTALLED { get; set; }

    [ForeignKey("RAIL_MANUFACTURER_ID")]
    [InverseProperty("RAIL")]
    public virtual RAIL_MANUFACTURER_L? RAIL_MANUFACTURER { get; set; }

    [ForeignKey("RAIL_TYPE_ID")]
    [InverseProperty("RAIL")]
    public virtual RAIL_TYPE_L? RAIL_TYPE { get; set; }
}

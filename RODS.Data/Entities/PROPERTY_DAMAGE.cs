using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "PROPERTY_DAMAGE_SEQ")]
public partial class PROPERTY_DAMAGE
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int PROPERTY_DAMAGE_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? PROPERTY_TYPE_ID { get; set; }

    public int? DAMAGE_LEVEL_ID { get; set; }

    public int? DAMAGE_QTY { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("DAMAGE_LEVEL_ID")]
    [InverseProperty("PROPERTY_DAMAGE")]
    public virtual DAMAGE_LEVEL_L? DAMAGE_LEVEL { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("PROPERTY_DAMAGE")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [ForeignKey("PROPERTY_TYPE_ID")]
    [InverseProperty("PROPERTY_DAMAGE")]
    public virtual PROPERTY_TYPE_L? PROPERTY_TYPE { get; set; }
}

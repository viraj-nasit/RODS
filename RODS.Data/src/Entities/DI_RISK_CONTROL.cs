using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "DI_ID", "TYPE_ID", "LEVEL_ID")]
public partial class DI_RISK_CONTROL
{
    [Key]
    public int DI_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? DI_NO { get; set; }

    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TYPE_ID { get; set; }

    [Key]
    public int LEVEL_ID { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? REMARKS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("DI_ID")]
    [InverseProperty("DI_RISK_CONTROL")]
    public virtual DI_DEFICIENCY_IDENT DI { get; set; } = null!;

    [ForeignKey("TYPE_ID, LEVEL_ID")]
    [InverseProperty("DI_RISK_CONTROL")]
    public virtual RISK_CONTROL_L RISK_CONTROL_L { get; set; } = null!;
}

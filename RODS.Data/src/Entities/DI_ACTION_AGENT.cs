using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("DI_ID", "ACTION_ID")]
public partial class DI_ACTION_AGENT
{
    [Key]
    public int DI_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? DI_NO { get; set; }

    public int OCC_ID { get; set; }

    [Key]
    public int ACTION_ID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AGENT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ACTION_DATE { get; set; }

    public int? ACTION_TYPE_ID { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? ACTION { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("ACTION_TYPE_ID")]
    [InverseProperty("DI_ACTION_AGENT")]
    public virtual ACTION_AGENT_TYPE_L? ACTION_TYPE { get; set; }

    [ForeignKey("DI_ID")]
    [InverseProperty("DI_ACTION_AGENT")]
    public virtual DI_DEFICIENCY_IDENT DI { get; set; } = null!;
}

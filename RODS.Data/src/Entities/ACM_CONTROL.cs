using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "ACM_ID")]
public partial class ACM_CONTROL
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int ACM_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? OCC_NO { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ACM_TYPE_CODE { get; set; }

    public int? ACM_TIER { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ACM_LEVEL_CODE { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? ACM_DESC { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("ACM_CONTROL")]
    public virtual ACM_SAFETY_ISSUE? ACM_SAFETY_ISSUE { get; set; }

    [InverseProperty("ACM_CONTROL")]
    public virtual ACM_SAFETY_SIGNIFICANT_EVENT? ACM_SAFETY_SIGNIFICANT_EVENT { get; set; }

    [InverseProperty("ACM_CONTROL")]
    public virtual ACM_UNSAFE_ACT? ACM_UNSAFE_ACT { get; set; }

    [InverseProperty("ACM_CONTROL")]
    public virtual ACM_UNSAFE_COND? ACM_UNSAFE_COND { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("ACM_CONTROL")]
    public virtual OCCURRENCE OCC { get; set; } = null!;
}

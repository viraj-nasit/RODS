using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "ACM_ID")]
public partial class ACM_SAFETY_ISSUE
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int ACM_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? OCC_NO { get; set; }

    public int? SI_ID { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? SI_DESC { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? SI_COMMENT { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID, ACM_ID")]
    [InverseProperty("ACM_SAFETY_ISSUE")]
    public virtual ACM_CONTROL ACM_CONTROL { get; set; } = null!;

    [ForeignKey("SI_ID")]
    [InverseProperty("ACM_SAFETY_ISSUE")]
    public virtual SAFETY_ISSUE_L? SI { get; set; }
}

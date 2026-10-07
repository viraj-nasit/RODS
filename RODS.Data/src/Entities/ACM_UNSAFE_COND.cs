using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "ACM_ID")]
public partial class ACM_UNSAFE_COND
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int ACM_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? OCC_NO { get; set; }

    public int? UC1_ID { get; set; }

    public int? UC2_ID { get; set; }

    public int? UC3_ID { get; set; }

    public int? UC4_ID { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? UC_DESC { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? UC_COMMENT { get; set; }

    public int? SI_ID { get; set; }

    public int? SSE_ID { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? RS_INITIAL_NO { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? RS_QUAL { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("ACM_UNSAFE_COND")]
    public virtual ICollection<ACM_COND_MODIFIER> ACM_COND_MODIFIER { get; set; } = new List<ACM_COND_MODIFIER>();

    [ForeignKey("OCC_ID, ACM_ID")]
    [InverseProperty("ACM_UNSAFE_COND")]
    public virtual ACM_CONTROL ACM_CONTROL { get; set; } = null!;

    [InverseProperty("ACM_UNSAFE_COND")]
    public virtual ICollection<DI_DEFICIENCY_IDENT> DI_DEFICIENCY_IDENT { get; set; } = new List<DI_DEFICIENCY_IDENT>();

    [InverseProperty("ACM_UNSAFE_COND")]
    public virtual ICollection<DI_RISK_ASSESS> DI_RISK_ASSESS { get; set; } = new List<DI_RISK_ASSESS>();

    [ForeignKey("SI_ID")]
    [InverseProperty("ACM_UNSAFE_COND")]
    public virtual SAFETY_ISSUE_L? SI { get; set; }

    [ForeignKey("SSE_ID")]
    [InverseProperty("ACM_UNSAFE_COND")]
    public virtual SAFETY_SIGNIFICANT_EVENT_L? SSE { get; set; }

    [ForeignKey("UC1_ID")]
    [InverseProperty("ACM_UNSAFE_CONDUC1")]
    public virtual UNSAFE_CONDITIONS_L? UC1 { get; set; }

    [ForeignKey("UC2_ID")]
    [InverseProperty("ACM_UNSAFE_CONDUC2")]
    public virtual UNSAFE_CONDITIONS_L? UC2 { get; set; }

    [ForeignKey("UC3_ID")]
    [InverseProperty("ACM_UNSAFE_CONDUC3")]
    public virtual UNSAFE_CONDITIONS_L? UC3 { get; set; }

    [ForeignKey("UC4_ID")]
    [InverseProperty("ACM_UNSAFE_CONDUC4")]
    public virtual UNSAFE_CONDITIONS_L? UC4 { get; set; }
}

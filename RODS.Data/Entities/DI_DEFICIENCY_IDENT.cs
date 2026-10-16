using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class DI_DEFICIENCY_IDENT
{
    [Key]
    public int DI_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? DI_NO { get; set; }

    public int? OCC_ID { get; set; }

    public int? ACM_ID { get; set; }

    public int? PROJ_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? OCC_NO { get; set; }

    public int? ORIGINATOR_ID { get; set; }

    public int? SUBMITTED_BY_ID { get; set; }

    public int? APPROVAL_ID { get; set; }

    public int? DI_RESULT_IND { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? DI_RESULT { get; set; }

    public int? DI_TRACKING_STATUS_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID, ACM_ID")]
    [InverseProperty("DI_DEFICIENCY_IDENT")]
    public virtual ACM_UNSAFE_COND? ACM_UNSAFE_COND { get; set; }

    [InverseProperty("DI")]
    public virtual ICollection<DI_ACTION_AGENT> DI_ACTION_AGENT { get; set; } = new List<DI_ACTION_AGENT>();

    [InverseProperty("DI")]
    public virtual ICollection<DI_DEFENCE_ANALYSIS> DI_DEFENCE_ANALYSIS { get; set; } = new List<DI_DEFENCE_ANALYSIS>();

    [InverseProperty("DI")]
    public virtual DI_DRAFT_COMMUNICATION? DI_DRAFT_COMMUNICATION { get; set; }

    [InverseProperty("DI")]
    public virtual ICollection<DI_REFERENCE> DI_REFERENCE { get; set; } = new List<DI_REFERENCE>();

    [InverseProperty("DI")]
    public virtual ICollection<DI_RISK_CONTROL> DI_RISK_CONTROL { get; set; } = new List<DI_RISK_CONTROL>();

    [InverseProperty("DI")]
    public virtual ICollection<DI_SC> DI_SC { get; set; } = new List<DI_SC>();

    [InverseProperty("DI")]
    public virtual DI_SUPPORTING_INFO? DI_SUPPORTING_INFO { get; set; }

    [ForeignKey("DI_TRACKING_STATUS_ID")]
    [InverseProperty("DI_DEFICIENCY_IDENT")]
    public virtual STATUS_L? DI_TRACKING_STATUS { get; set; }

    [InverseProperty("DI")]
    public virtual ICollection<DI_TRACKING_TRANS> DI_TRACKING_TRANS { get; set; } = new List<DI_TRACKING_TRANS>();

    [ForeignKey("SUBMITTED_BY_ID")]
    [InverseProperty("DI_DEFICIENCY_IDENT")]
    public virtual REGION_L? SUBMITTED_BY { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "ACM_ID", "ASSESS_LEVEL_ID")]
public partial class DI_RISK_ASSESS
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int ACM_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? OCC_NO { get; set; }

    [Key]
    public int ASSESS_LEVEL_ID { get; set; }

    public int? SEVERITY_ID { get; set; }

    public int? PROBABILITY_ID { get; set; }

    public int? PUBLIC_INTEREST_ID { get; set; }

    public int? EXTENT_UC_ID { get; set; }

    public int? RECOGNITION_UC_ID { get; set; }

    public int? REMEDIAL_ACTION_ID { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? ADVERSE_CONSEQUENCE { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? PROBABILITY_RATIONALE { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? SEVERITY_RATIONALE { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? PUBLIC_INTEREST_RATIONALE { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? EXTENT_RATIONALE { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? RECOGNITION_RATIONALE { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? REMEDIAL_RATIONALE { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID, ACM_ID")]
    [InverseProperty("DI_RISK_ASSESS")]
    public virtual ACM_UNSAFE_COND ACM_UNSAFE_COND { get; set; } = null!;

    [ForeignKey("EXTENT_UC_ID")]
    [InverseProperty("DI_RISK_ASSESS")]
    public virtual EXTENT_UC_L? EXTENT_UC { get; set; }

    [ForeignKey("PROBABILITY_ID")]
    [InverseProperty("DI_RISK_ASSESS")]
    public virtual PROBABILITY_L? PROBABILITY { get; set; }

    [ForeignKey("PUBLIC_INTEREST_ID")]
    [InverseProperty("DI_RISK_ASSESS")]
    public virtual PUBLIC_INTEREST_L? PUBLIC_INTEREST { get; set; }

    [ForeignKey("RECOGNITION_UC_ID")]
    [InverseProperty("DI_RISK_ASSESS")]
    public virtual RECOGNITION_UC_L? RECOGNITION_UC { get; set; }

    [ForeignKey("REMEDIAL_ACTION_ID")]
    [InverseProperty("DI_RISK_ASSESS")]
    public virtual REMEDIAL_ACTION_L? REMEDIAL_ACTION { get; set; }

    [ForeignKey("SEVERITY_ID, PROBABILITY_ID")]
    [InverseProperty("DI_RISK_ASSESS")]
    public virtual RISK_LEVEL_L? RISK_LEVEL_L { get; set; }

    [ForeignKey("SEVERITY_ID")]
    [InverseProperty("DI_RISK_ASSESS")]
    public virtual SEVERITY_L? SEVERITY { get; set; }
}

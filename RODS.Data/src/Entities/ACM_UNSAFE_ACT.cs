using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "ACM_ID")]
public partial class ACM_UNSAFE_ACT
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int ACM_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? OCC_NO { get; set; }

    public int? UA1_ID { get; set; }

    public int? UA2_ID { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? UA_DESC { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? UA_COMMENT { get; set; }

    public int? PERSON_ID { get; set; }

    public int? INTENT_ID { get; set; }

    public int? ERROR_TYPE_ID { get; set; }

    public int? PERFORMANCE_LEVEL_ID { get; set; }

    public int? FAILURE_CLASS_ID { get; set; }

    public int? FAILURE_MODE_ID { get; set; }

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

    [ForeignKey("OCC_ID, ACM_ID")]
    [InverseProperty("ACM_UNSAFE_ACT")]
    public virtual ACM_CONTROL ACM_CONTROL { get; set; } = null!;

    [ForeignKey("ERROR_TYPE_ID")]
    [InverseProperty("ACM_UNSAFE_ACT")]
    public virtual ERROR_TYPE_L? ERROR_TYPE { get; set; }

    [ForeignKey("FAILURE_CLASS_ID")]
    [InverseProperty("ACM_UNSAFE_ACT")]
    public virtual FAILURE_CLASS_L? FAILURE_CLASS { get; set; }

    [ForeignKey("FAILURE_MODE_ID")]
    [InverseProperty("ACM_UNSAFE_ACT")]
    public virtual FAILURE_MODE_L? FAILURE_MODE { get; set; }

    [ForeignKey("INTENT_ID")]
    [InverseProperty("ACM_UNSAFE_ACT")]
    public virtual INTENTIONALITY_L? INTENT { get; set; }

    [ForeignKey("PERFORMANCE_LEVEL_ID")]
    [InverseProperty("ACM_UNSAFE_ACT")]
    public virtual PERFORMANCE_LEVEL_L? PERFORMANCE_LEVEL { get; set; }

    [ForeignKey("PERSON_ID")]
    [InverseProperty("ACM_UNSAFE_ACT")]
    public virtual PERSON_L? PERSON { get; set; }

    [ForeignKey("UA1_ID")]
    [InverseProperty("ACM_UNSAFE_ACTUA1")]
    public virtual UNSAFE_ACTS_L? UA1 { get; set; }

    [ForeignKey("UA2_ID")]
    [InverseProperty("ACM_UNSAFE_ACTUA2")]
    public virtual UNSAFE_ACTS_L? UA2 { get; set; }
}

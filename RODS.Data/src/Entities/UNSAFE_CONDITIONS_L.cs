using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class UNSAFE_CONDITIONS_L
{
    [Key]
    public int UC_ID { get; set; }

    public int? UC_PARENT { get; set; }

    public int? FATIGUE_IND { get; set; }

    public bool? STATUS { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DESC_ENG { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("UC1")]
    public virtual ICollection<ACM_UNSAFE_COND> ACM_UNSAFE_CONDUC1 { get; set; } = new List<ACM_UNSAFE_COND>();

    [InverseProperty("UC2")]
    public virtual ICollection<ACM_UNSAFE_COND> ACM_UNSAFE_CONDUC2 { get; set; } = new List<ACM_UNSAFE_COND>();

    [InverseProperty("UC3")]
    public virtual ICollection<ACM_UNSAFE_COND> ACM_UNSAFE_CONDUC3 { get; set; } = new List<ACM_UNSAFE_COND>();

    [InverseProperty("UC4")]
    public virtual ICollection<ACM_UNSAFE_COND> ACM_UNSAFE_CONDUC4 { get; set; } = new List<ACM_UNSAFE_COND>();

    [InverseProperty("CONDITION_TYPE")]
    public virtual ICollection<CONDITION_MODIFIER_XRF> CONDITION_MODIFIER_XRF { get; set; } = new List<CONDITION_MODIFIER_XRF>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class SAFETY_SIGNIFICANT_EVENT_L
{
    [Key]
    public int SSE_ID { get; set; }

    public int? STATUS { get; set; }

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

    [InverseProperty("SSE")]
    public virtual ICollection<ACM_SAFETY_SIGNIFICANT_EVENT> ACM_SAFETY_SIGNIFICANT_EVENT { get; set; } = new List<ACM_SAFETY_SIGNIFICANT_EVENT>();

    [InverseProperty("SSE")]
    public virtual ICollection<ACM_UNSAFE_COND> ACM_UNSAFE_COND { get; set; } = new List<ACM_UNSAFE_COND>();
}

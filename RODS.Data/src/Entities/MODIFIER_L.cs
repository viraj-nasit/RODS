using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class MODIFIER_L
{
    [Key]
    public int MODIFIER_ID { get; set; }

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

    [InverseProperty("MODIFIER")]
    public virtual ICollection<ACM_COND_MODIFIER> ACM_COND_MODIFIER { get; set; } = new List<ACM_COND_MODIFIER>();

    [InverseProperty("MODIFIER")]
    public virtual ICollection<CONDITION_MODIFIER_XRF> CONDITION_MODIFIER_XRF { get; set; } = new List<CONDITION_MODIFIER_XRF>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class CAUSE_CODE_L
{
    [Key]
    public int CAUSE_CODE_ID { get; set; }

    public int? CAUSE_CODE_PARENT_ID { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? FRA_CODE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("CAUSE_CODE")]
    public virtual ICollection<CONTRIBUTING_CAUSE_CODES> CONTRIBUTING_CAUSE_CODES { get; set; } = new List<CONTRIBUTING_CAUSE_CODES>();

    [InverseProperty("PRIME_RWY_CAUSE_CODE")]
    public virtual ICollection<OCCURRENCE> OCCURRENCE { get; set; } = new List<OCCURRENCE>();
}

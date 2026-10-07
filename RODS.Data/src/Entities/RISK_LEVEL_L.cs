using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("SEVERITY_ID", "PROBABILITY_ID")]
public partial class RISK_LEVEL_L
{
    [Key]
    public int SEVERITY_ID { get; set; }

    [Key]
    public int PROBABILITY_ID { get; set; }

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

    [InverseProperty("RISK_LEVEL_L")]
    public virtual ICollection<DI_RISK_ASSESS> DI_RISK_ASSESS { get; set; } = new List<DI_RISK_ASSESS>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class REMEDIAL_ACTION_L
{
    [Key]
    public int REMEDIAL_ACTION_ID { get; set; }

    public int? STATUS { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DESC_ENG { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int? ALTERNATE_ORDER_SEQ { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("REMEDIAL_ACTION")]
    public virtual ICollection<DI_RISK_ASSESS> DI_RISK_ASSESS { get; set; } = new List<DI_RISK_ASSESS>();
}

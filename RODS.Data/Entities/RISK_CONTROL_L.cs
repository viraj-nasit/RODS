using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("TYPE_ID", "LEVEL_ID")]
public partial class RISK_CONTROL_L
{
    [Key]
    public int TYPE_ID { get; set; }

    [Key]
    public int LEVEL_ID { get; set; }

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

    [InverseProperty("RISK_CONTROL_L")]
    public virtual ICollection<DI_RISK_CONTROL> DI_RISK_CONTROL { get; set; } = new List<DI_RISK_CONTROL>();

    [ForeignKey("LEVEL_ID")]
    [InverseProperty("RISK_CONTROL_L")]
    public virtual RISK_CONTROL_LEVEL_L LEVEL { get; set; } = null!;
}

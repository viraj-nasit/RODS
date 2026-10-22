using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("TYPE_ID", "LEVEL_ID")]
public partial class DEFENCE_ANALYSIS_L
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

    [InverseProperty("DEFENCE_ANALYSIS_L")]
    public virtual ICollection<DI_DEFENCE_ANALYSIS> DI_DEFENCE_ANALYSIS { get; set; } = new List<DI_DEFENCE_ANALYSIS>();

    [ForeignKey("LEVEL_ID")]
    [InverseProperty("DEFENCE_ANALYSIS_L")]
    public virtual DEFENCE_ANALYSIS_LEVEL_L LEVEL { get; set; } = null!;
}

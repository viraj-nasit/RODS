using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "DI_ID", "TYPE_ID", "LEVEL_ID")]
public partial class DI_DEFENCE_ANALYSIS
{
    [Key]
    public int DI_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? DI_NO { get; set; }

    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TYPE_ID { get; set; }

    [Key]
    public int LEVEL_ID { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? NOT_PROVIDED { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? DID_NOT_USE { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FAILED { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? NOT_FOUND { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? MORE_DEFENCES { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? REMARKS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("TYPE_ID, LEVEL_ID")]
    [InverseProperty("DI_DEFENCE_ANALYSIS")]
    public virtual DEFENCE_ANALYSIS_L DEFENCE_ANALYSIS_L { get; set; } = null!;

    [ForeignKey("DI_ID")]
    [InverseProperty("DI_DEFENCE_ANALYSIS")]
    public virtual DI_DEFICIENCY_IDENT DI { get; set; } = null!;
}

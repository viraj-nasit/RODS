using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("DI_ID", "DI_TRACKING_ID", "DI_TRACKING_SEQ")]
public partial class DI_TRACKING_TRANS
{
    [Key]
    public int DI_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? DI_NO { get; set; }

    [Key]
    public int DI_TRACKING_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DI_TRACKING_DATE { get; set; }

    [Key]
    public int DI_TRACKING_SEQ { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("DI_ID")]
    [InverseProperty("DI_TRACKING_TRANS")]
    public virtual DI_DEFICIENCY_IDENT DI { get; set; } = null!;

    [ForeignKey("DI_TRACKING_ID")]
    [InverseProperty("DI_TRACKING_TRANS")]
    public virtual DI_TRACKING_L DI_TRACKING { get; set; } = null!;
}

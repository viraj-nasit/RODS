using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("DI_ID", "SC_ID", "SC_TRACKING_ID", "SC_TRACKING_SEQ")]
public partial class DI_SC_TRACKING
{
    [Key]
    public int DI_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? DI_NO { get; set; }

    [Key]
    public int SC_ID { get; set; }

    [Key]
    public int SC_TRACKING_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SC_TRACKING_DATE { get; set; }

    [Key]
    public int SC_TRACKING_SEQ { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("DI_ID, SC_ID")]
    [InverseProperty("DI_SC_TRACKING")]
    public virtual DI_SC DI_SC { get; set; } = null!;

    [ForeignKey("SC_TRACKING_ID")]
    [InverseProperty("DI_SC_TRACKING")]
    public virtual SC_TRACKING_L SC_TRACKING { get; set; } = null!;
}

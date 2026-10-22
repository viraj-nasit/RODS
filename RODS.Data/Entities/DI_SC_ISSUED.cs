using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("DI_ID", "SC_ID")]
public partial class DI_SC_ISSUED
{
    [Key]
    public int SC_ID { get; set; }

    [Key]
    public int DI_ID { get; set; }

    [StringLength(8)]
    public string? DI_NO { get; set; }

    [Unicode(false)]
    public string? SC_ISSUED { get; set; }

    [StringLength(10)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("DI_ID, SC_ID")]
    [InverseProperty("DI_SC_ISSUED")]
    public virtual DI_SC DI_SC { get; set; } = null!;
}

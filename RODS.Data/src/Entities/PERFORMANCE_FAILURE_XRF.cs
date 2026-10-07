using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("PERFORMANCE_LEVEL_ID", "FAILURE_CLASS_ID")]
public partial class PERFORMANCE_FAILURE_XRF
{
    [Key]
    public int PERFORMANCE_LEVEL_ID { get; set; }

    [Key]
    public int FAILURE_CLASS_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("FAILURE_CLASS_ID")]
    [InverseProperty("PERFORMANCE_FAILURE_XRF")]
    public virtual FAILURE_CLASS_L FAILURE_CLASS { get; set; } = null!;

    [ForeignKey("PERFORMANCE_LEVEL_ID")]
    [InverseProperty("PERFORMANCE_FAILURE_XRF")]
    public virtual PERFORMANCE_LEVEL_L PERFORMANCE_LEVEL { get; set; } = null!;
}

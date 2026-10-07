using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("ERROR_TYPE_ID", "PERFORMANCE_LEVEL_ID")]
public partial class ERROR_PERFORMANCE_XRF
{
    [Key]
    public int ERROR_TYPE_ID { get; set; }

    [Key]
    public int PERFORMANCE_LEVEL_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("ERROR_TYPE_ID")]
    [InverseProperty("ERROR_PERFORMANCE_XRF")]
    public virtual ERROR_TYPE_L ERROR_TYPE { get; set; } = null!;

    [ForeignKey("PERFORMANCE_LEVEL_ID")]
    [InverseProperty("ERROR_PERFORMANCE_XRF")]
    public virtual PERFORMANCE_LEVEL_L PERFORMANCE_LEVEL { get; set; } = null!;
}

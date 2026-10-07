using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("FAILURE_CLASS_ID", "FAILURE_MODE_ID")]
public partial class FAILURE_CLASS_MODE_XRF
{
    [Key]
    public int FAILURE_CLASS_ID { get; set; }

    [Key]
    public int FAILURE_MODE_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("FAILURE_CLASS_ID")]
    [InverseProperty("FAILURE_CLASS_MODE_XRF")]
    public virtual FAILURE_CLASS_L FAILURE_CLASS { get; set; } = null!;

    [ForeignKey("FAILURE_MODE_ID")]
    [InverseProperty("FAILURE_CLASS_MODE_XRF")]
    public virtual FAILURE_MODE_L FAILURE_MODE { get; set; } = null!;
}

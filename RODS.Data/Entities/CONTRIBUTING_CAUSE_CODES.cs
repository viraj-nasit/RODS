using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "CAUSE_CODE_ID")]
public partial class CONTRIBUTING_CAUSE_CODES
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int CAUSE_CODE_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("CAUSE_CODE_ID")]
    [InverseProperty("CONTRIBUTING_CAUSE_CODES")]
    public virtual CAUSE_CODE_L CAUSE_CODE { get; set; } = null!;

    [ForeignKey("OCC_ID")]
    [InverseProperty("CONTRIBUTING_CAUSE_CODES")]
    public virtual OCCURRENCE OCC { get; set; } = null!;
}

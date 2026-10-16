using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "ACM_ID", "MODIFIER_ID")]
public partial class ACM_COND_MODIFIER
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int ACM_ID { get; set; }

    [Key]
    public int MODIFIER_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID, ACM_ID")]
    [InverseProperty("ACM_COND_MODIFIER")]
    public virtual ACM_UNSAFE_COND ACM_UNSAFE_COND { get; set; } = null!;

    [ForeignKey("MODIFIER_ID")]
    [InverseProperty("ACM_COND_MODIFIER")]
    public virtual MODIFIER_L MODIFIER { get; set; } = null!;
}

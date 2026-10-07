using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("CONDITION_TYPE_ID", "MODIFIER_ID")]
public partial class CONDITION_MODIFIER_XRF
{
    [Key]
    public int CONDITION_TYPE_ID { get; set; }

    [Key]
    public int MODIFIER_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("CONDITION_TYPE_ID")]
    [InverseProperty("CONDITION_MODIFIER_XRF")]
    public virtual UNSAFE_CONDITIONS_L CONDITION_TYPE { get; set; } = null!;

    [ForeignKey("MODIFIER_ID")]
    [InverseProperty("CONDITION_MODIFIER_XRF")]
    public virtual MODIFIER_L MODIFIER { get; set; } = null!;
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ", "RS_INITIAL_SEQ", "EMERGENCY_EQUIPMENT_SEQ")]
public partial class EMERGENCY_EQUIPMENT
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRAIN_SEQ { get; set; }

    [Key]
    public int RS_INITIAL_SEQ { get; set; }

    [Key]
    public int EMERGENCY_EQUIPMENT_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [StringLength(11)]
    [Unicode(false)]
    public string RS_INITIAL_NO { get; set; } = null!;

    public int? EQUIPMENT_EFFECTIVE_IND { get; set; }

    public int? EMERGENCY_EQUIPMENT_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("EMERGENCY_EQUIPMENT_ID")]
    [InverseProperty("EMERGENCY_EQUIPMENT")]
    public virtual EMERGENCY_EQUIPMENT_L? EMERGENCY_EQUIPMENTNavigation { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ")]
    [InverseProperty("EMERGENCY_EQUIPMENT")]
    public virtual ROLLING_STOCK ROLLING_STOCK { get; set; } = null!;
}

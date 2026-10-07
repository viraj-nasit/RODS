using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ", "WAYSIDE_EQUIPMENT_SEQ")]
public partial class WAYSIDE_EQUIPMENT
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRAIN_SEQ { get; set; }

    [Key]
    public int WAYSIDE_EQUIPMENT_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? WAYSIDE_INSTALL_TYPE_ID { get; set; }

    public int? WAYSIDE_WORK_IND { get; set; }

    public int? WAYSIDE_LINKED_IND { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? WAYSIDE_SIGNAL_MILES { get; set; }

    public int? WAYSIDE_READINGS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ")]
    [InverseProperty("WAYSIDE_EQUIPMENT")]
    public virtual TRAIN TRAIN { get; set; } = null!;

    [ForeignKey("WAYSIDE_INSTALL_TYPE_ID")]
    [InverseProperty("WAYSIDE_EQUIPMENT")]
    public virtual WAYSIDE_INSTALL_TYPE_L? WAYSIDE_INSTALL_TYPE { get; set; }
}

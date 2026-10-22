using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "COMPONENT_SEQ")]
public partial class COMPONENT
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int COMPONENT_SEQ { get; set; }

    public int? TRAIN_SEQ { get; set; }

    public int? RS_INITIAL_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [StringLength(11)]
    [Unicode(false)]
    public string? RS_INITIAL_NO { get; set; }

    public int? SUSPECTED_FAILURE_IND { get; set; }

    public int? PART_NAME_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MANUFACTURER { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? PART_MODEL { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? MANUFACTURED_DT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_OVERHAUL_DT { get; set; }

    public int? TESTED_IND { get; set; }

    public int? LAB_NAME_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DATE_SENT { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? PROJECT_NO { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("LAB_NAME_ID")]
    [InverseProperty("COMPONENT")]
    public virtual LAB_NAME_L? LAB_NAME { get; set; }

    [ForeignKey("PART_NAME_ID")]
    [InverseProperty("COMPONENT")]
    public virtual PART_NAME_L? PART_NAME { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ")]
    [InverseProperty("COMPONENT")]
    public virtual ROLLING_STOCK? ROLLING_STOCK { get; set; }
}

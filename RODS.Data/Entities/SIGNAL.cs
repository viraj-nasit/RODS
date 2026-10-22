using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ")]
public partial class SIGNAL
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRAIN_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string? SIGNAL_NO { get; set; }

    public int? SIGNAL_TYPE_ID { get; set; }

    public int? SIGNAL_WORK_IND { get; set; }

    public int? SIGNAL_OBSTRUCT_IND { get; set; }

    public int? SIGNAL_APPLICATION_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("SIGNAL_APPLICATION_ID")]
    [InverseProperty("SIGNAL")]
    public virtual SIGNAL_APPLICATION_L? SIGNAL_APPLICATION { get; set; }

    [ForeignKey("SIGNAL_TYPE_ID")]
    [InverseProperty("SIGNAL")]
    public virtual SIGNAL_TYPE_L? SIGNAL_TYPE { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ")]
    [InverseProperty("SIGNAL")]
    public virtual TRAIN TRAIN { get; set; } = null!;
}

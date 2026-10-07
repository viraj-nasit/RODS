using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ", "RS_INITIAL_SEQ", "RS_EVACUATION_SEQ")]
public partial class RS_EVACUATION
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRAIN_SEQ { get; set; }

    [Key]
    public int RS_INITIAL_SEQ { get; set; }

    [Key]
    public int RS_EVACUATION_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [StringLength(11)]
    [Unicode(false)]
    public string RS_INITIAL_NO { get; set; } = null!;

    public int? EASE_OF_EGRESS_ID { get; set; }

    public int? EGRESS_ROUTE_TYPE_ID { get; set; }

    public int? EGRESS_DIFFICULT_IND { get; set; }

    public int? EGRESS_DIFFICULT_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("EASE_OF_EGRESS_ID")]
    [InverseProperty("RS_EVACUATION")]
    public virtual EASE_OF_EGRESS_L? EASE_OF_EGRESS { get; set; }

    [ForeignKey("EGRESS_DIFFICULT_ID")]
    [InverseProperty("RS_EVACUATION")]
    public virtual EGRESS_DIFFICULT_L? EGRESS_DIFFICULT { get; set; }

    [ForeignKey("EGRESS_ROUTE_TYPE_ID")]
    [InverseProperty("RS_EVACUATION")]
    public virtual EGRESS_ROUTE_TYPE_L? EGRESS_ROUTE_TYPE { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ")]
    [InverseProperty("RS_EVACUATION")]
    public virtual ROLLING_STOCK ROLLING_STOCK { get; set; } = null!;
}

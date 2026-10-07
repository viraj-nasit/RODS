using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ", "RS_INITIAL_SEQ")]
public partial class ROLLING_STOCK
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRAIN_SEQ { get; set; }

    [Key]
    public int RS_INITIAL_SEQ { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string RS_INITIAL_NO { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string RS_INITIAL { get; set; } = null!;

    public int RS_NO { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? RS_QUAL { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? RS_TYPE_ID { get; set; }

    public int? POSITION_IN_TRAIN { get; set; }

    public int? DG_CAR_IND { get; set; }

    public int? DERAILED_RS_IND { get; set; }

    public int? DG_RELEASED_CAR_IND { get; set; }

    public int? FUEL_LOST_IND { get; set; }

    public int? FUEL_LOST_TYPE_ID { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? FUEL_LOST_QTY { get; set; }

    public int? CAR_LOAD_STATUS_ID { get; set; }

    public int? CAR_OVERLOAD_IND { get; set; }

    public int? EVAC_EGRESS_IND { get; set; }

    public int? CRASH_INFO_AVAIL_IND { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    public int? CAR_BODIES { get; set; }

    [ForeignKey("CAR_LOAD_STATUS_ID")]
    [InverseProperty("ROLLING_STOCK")]
    public virtual CAR_LOAD_STATUS_L? CAR_LOAD_STATUS { get; set; }

    [InverseProperty("ROLLING_STOCK")]
    public virtual ICollection<COMPONENT> COMPONENT { get; set; } = new List<COMPONENT>();

    [InverseProperty("ROLLING_STOCK")]
    public virtual CRASHWORTHINESS? CRASHWORTHINESS { get; set; }

    [InverseProperty("ROLLING_STOCK")]
    public virtual DG_CARGO? DG_CARGO { get; set; }

    [InverseProperty("ROLLING_STOCK")]
    public virtual ICollection<EMERGENCY_EQUIPMENT> EMERGENCY_EQUIPMENT { get; set; } = new List<EMERGENCY_EQUIPMENT>();

    [InverseProperty("ROLLING_STOCK")]
    public virtual EQUIPMENT? EQUIPMENT { get; set; }

    [ForeignKey("FUEL_LOST_TYPE_ID")]
    [InverseProperty("ROLLING_STOCK")]
    public virtual FUEL_LOST_TYPE_L? FUEL_LOST_TYPE { get; set; }

    [InverseProperty("ROLLING_STOCK")]
    public virtual ICollection<RS_EVACUATION> RS_EVACUATION { get; set; } = new List<RS_EVACUATION>();

    [ForeignKey("RS_TYPE_ID")]
    [InverseProperty("ROLLING_STOCK")]
    public virtual RS_TYPE_L? RS_TYPE { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ")]
    [InverseProperty("ROLLING_STOCK")]
    public virtual TRAIN TRAIN { get; set; } = null!;
}

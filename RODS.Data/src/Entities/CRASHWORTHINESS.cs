using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ", "RS_INITIAL_SEQ")]
public partial class CRASHWORTHINESS
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRAIN_SEQ { get; set; }

    [Key]
    public int RS_INITIAL_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [StringLength(11)]
    [Unicode(false)]
    public string RS_INITIAL_NO { get; set; } = null!;

    public int? NO_PERSONS_EVAC { get; set; }

    public int? CONSTRUCTION_MATERIAL_ID { get; set; }

    public int? DAMAGE_LOCATION_ID { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? DAMAGE_DETAILS { get; set; }

    public int? RS_OVERTURNED { get; set; }

    public int? RS_CLIMBED { get; set; }

    public int? RS_LEANED { get; set; }

    public int? RS_SLID { get; set; }

    public int? RS_DESTROYED { get; set; }

    public int? VOLUME_DECREASED_PCT { get; set; }

    public int? RS_UPRIGHT { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? EVACUATION_DETAILS { get; set; }

    [ForeignKey("CONSTRUCTION_MATERIAL_ID")]
    [InverseProperty("CRASHWORTHINESS")]
    public virtual CONSTRUCTION_MATERIAL_L? CONSTRUCTION_MATERIAL { get; set; }

    [ForeignKey("DAMAGE_LOCATION_ID")]
    [InverseProperty("CRASHWORTHINESS")]
    public virtual DAMAGE_LOCATION_L? DAMAGE_LOCATION { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ")]
    [InverseProperty("CRASHWORTHINESS")]
    public virtual ROLLING_STOCK ROLLING_STOCK { get; set; } = null!;
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class CROSSING
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? NO_TRACKS { get; set; }

    public int? XING_IMPACT_TYPE_ID { get; set; }

    public int? XING_TYPE_ID { get; set; }

    public int? XING_LOCATION_ID { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? STREET { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? XING_SUBD_NAME { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? XING_SUBD_MILEAGE { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? XING_SPUR_NAME { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? XING_SPUR_MILEAGE { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? XING_TC_NO { get; set; }

    public int? HWY_SIGN_TYPE_ID { get; set; }

    public int? XING_ROAD_SPEED { get; set; }

    public int? NO_XING_TRAINS_DAILY { get; set; }

    public int? NO_XING_VEHICLE_DAILY { get; set; }

    public int? NO_XING_SWITCH_MOVEMENTS_DAILY { get; set; }

    public int? XING_ANGLE { get; set; }

    public int? XING_SIGHTLINE_ID { get; set; }

    public int? XING_GRADIENT_PCT { get; set; }

    public int? XING_ROAD_APPROACH_ID { get; set; }

    public int? ANTI_WHISTLING_IND { get; set; }

    public int? SIDEWALK_CROSSING_IND { get; set; }

    public int? FLAGMAN_IN_POSITION_IND { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("HWY_SIGN_TYPE_ID")]
    [InverseProperty("CROSSING")]
    public virtual HWY_SIGN_TYPE_L? HWY_SIGN_TYPE { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("CROSSING")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [ForeignKey("XING_IMPACT_TYPE_ID")]
    [InverseProperty("CROSSING")]
    public virtual XING_IMPACT_TYPE_L? XING_IMPACT_TYPE { get; set; }

    [ForeignKey("XING_LOCATION_ID")]
    [InverseProperty("CROSSING")]
    public virtual XING_LOCATION_L? XING_LOCATION { get; set; }

    [ForeignKey("XING_ROAD_APPROACH_ID")]
    [InverseProperty("CROSSING")]
    public virtual XING_ROAD_APPROACH_L? XING_ROAD_APPROACH { get; set; }

    [ForeignKey("XING_SIGHTLINE_ID")]
    [InverseProperty("CROSSING")]
    public virtual XING_SIGHTLINE_L? XING_SIGHTLINE { get; set; }

    [ForeignKey("XING_TYPE_ID")]
    [InverseProperty("CROSSING")]
    public virtual XING_TYPE_L? XING_TYPE { get; set; }
}

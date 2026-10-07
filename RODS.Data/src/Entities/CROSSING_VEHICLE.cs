using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class CROSSING_VEHICLE
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? NO_VEHICLES_INVOLVED { get; set; }

    public int? DRIVER_ACTION_ID { get; set; }

    public int? NO_OCCUPANTS { get; set; }

    public int? DRIVER_AGE { get; set; }

    public int? GENDER_ID { get; set; }

    public int? VEHICLE_TYPE_ID { get; set; }

    public int? VEHICLE_ABANDONED_IND { get; set; }

    public int? VEHICLE_DIRECTION_ID { get; set; }

    public int? ROAD_CONDITION_ID { get; set; }

    public int? VEHICLE_CARRYING_DG_IND { get; set; }

    public int? PRODUCT_TYPE_ID { get; set; }

    public int? VEHICLE_RELEASED_DG_IND { get; set; }

    public int? DRIVER_VISIBILITY_OBSTRUCT_IND { get; set; }

    public int? DRIVER_VISIBILITY_TYPE_ID { get; set; }

    public int? SKID_MARKS_IND { get; set; }

    public int? SEAT_BELTS_IND { get; set; }

    public int? RADIO_TAPE_ON_IND { get; set; }

    public int? HEAT_AC_ON_IND { get; set; }

    public int? WINDOWS_CLOSED_IND { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("DRIVER_ACTION_ID")]
    [InverseProperty("CROSSING_VEHICLE")]
    public virtual DRIVER_ACTION_L? DRIVER_ACTION { get; set; }

    [ForeignKey("DRIVER_VISIBILITY_TYPE_ID")]
    [InverseProperty("CROSSING_VEHICLE")]
    public virtual DRIVER_VISIBILITY_TYPE_L? DRIVER_VISIBILITY_TYPE { get; set; }

    [ForeignKey("GENDER_ID")]
    [InverseProperty("CROSSING_VEHICLE")]
    public virtual GENDER_L? GENDER { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("CROSSING_VEHICLE")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [ForeignKey("PRODUCT_TYPE_ID")]
    [InverseProperty("CROSSING_VEHICLE")]
    public virtual PRODUCT_TYPE_L? PRODUCT_TYPE { get; set; }

    [ForeignKey("ROAD_CONDITION_ID")]
    [InverseProperty("CROSSING_VEHICLE")]
    public virtual ROAD_CONDITION_L? ROAD_CONDITION { get; set; }

    [ForeignKey("VEHICLE_DIRECTION_ID")]
    [InverseProperty("CROSSING_VEHICLE")]
    public virtual DIRECTION_L? VEHICLE_DIRECTION { get; set; }

    [ForeignKey("VEHICLE_TYPE_ID")]
    [InverseProperty("CROSSING_VEHICLE")]
    public virtual VEHICLE_TYPE_L? VEHICLE_TYPE { get; set; }
}

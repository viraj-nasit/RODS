using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class ENVIRO_CONDITION
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? WEATHER_SOURCE_ID { get; set; }

    public int? TEMPERATURE { get; set; }

    public int? WIND_ID { get; set; }

    public int? SKY_CONDITION_ID { get; set; }

    public int? LIGHT_CONDITION_ID { get; set; }

    public int? TRAIN_VISIBILITY_OBSTRUCT_IND { get; set; }

    public int? TRAIN_VISIBILITY_TYPE_ID { get; set; }

    public int? VISIBILITY_FT { get; set; }

    public int? PRECIPITATION_TYPE_ID { get; set; }

    public int? PRECIPITATION_INTENSITY_ID { get; set; }

    public int? GROUND_CONDITION_TYPE_ID { get; set; }

    public int? ADJACENT_LAND_TYPE_ID { get; set; }

    public int? TOPOGRAPHY_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("ADJACENT_LAND_TYPE_ID")]
    [InverseProperty("ENVIRO_CONDITION")]
    public virtual ADJ_LAND_TYPE_L? ADJACENT_LAND_TYPE { get; set; }

    [ForeignKey("GROUND_CONDITION_TYPE_ID")]
    [InverseProperty("ENVIRO_CONDITION")]
    public virtual GROUND_CONDITION_TYPE_L? GROUND_CONDITION_TYPE { get; set; }

    [ForeignKey("LIGHT_CONDITION_ID")]
    [InverseProperty("ENVIRO_CONDITION")]
    public virtual LIGHT_CONDITION_L? LIGHT_CONDITION { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("ENVIRO_CONDITION")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [ForeignKey("PRECIPITATION_INTENSITY_ID")]
    [InverseProperty("ENVIRO_CONDITION")]
    public virtual PRECIPITATION_INTENSITY_L? PRECIPITATION_INTENSITY { get; set; }

    [ForeignKey("PRECIPITATION_TYPE_ID")]
    [InverseProperty("ENVIRO_CONDITION")]
    public virtual PRECIPITATION_TYPE_L? PRECIPITATION_TYPE { get; set; }

    [ForeignKey("SKY_CONDITION_ID")]
    [InverseProperty("ENVIRO_CONDITION")]
    public virtual SKY_CONDITION_L? SKY_CONDITION { get; set; }

    [ForeignKey("TOPOGRAPHY_ID")]
    [InverseProperty("ENVIRO_CONDITION")]
    public virtual TOPOGRAPHY_L? TOPOGRAPHY { get; set; }

    [ForeignKey("TRAIN_VISIBILITY_TYPE_ID")]
    [InverseProperty("ENVIRO_CONDITION")]
    public virtual TRAIN_VISIBILITY_TYPE_L? TRAIN_VISIBILITY_TYPE { get; set; }

    [ForeignKey("WEATHER_SOURCE_ID")]
    [InverseProperty("ENVIRO_CONDITION")]
    public virtual WEATHER_SOURCE_L? WEATHER_SOURCE { get; set; }

    [ForeignKey("WIND_ID")]
    [InverseProperty("ENVIRO_CONDITION")]
    public virtual WIND_L? WIND { get; set; }
}

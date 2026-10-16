using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class OFF_TRAIN_INJURIES
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? OFF_FATAL_EMPLOYEE { get; set; }

    public int? OFF_MINOR_EMPLOYEE { get; set; }

    public int? OFF_SERIOUS_EMPLOYEE { get; set; }

    public int? OFF_FATAL_MOTORIST { get; set; }

    public int? OFF_MINOR_MOTORIST { get; set; }

    public int? OFF_SERIOUS_MOTORIST { get; set; }

    public int? OFF_FATAL_MOTOR_PASS { get; set; }

    public int? OFF_MINOR_MOTOR_PASS { get; set; }

    public int? OFF_SERIOUS_MOTOR_PASS { get; set; }

    public int? OFF_FATAL_PASSENGER { get; set; }

    public int? OFF_MINOR_PASSENGER { get; set; }

    public int? OFF_SERIOUS_PASSENGER { get; set; }

    public int? OFF_FATAL_PEDESTRIAN { get; set; }

    public int? OFF_MINOR_PEDESTRIAN { get; set; }

    public int? OFF_SERIOUS_PEDESTRIAN { get; set; }

    public int? OFF_FATAL_TRESPASSER { get; set; }

    public int? OFF_MINOR_TRESPASSER { get; set; }

    public int? OFF_SERIOUS_TRESPASSER { get; set; }

    public int? OFF_FATAL_OTHER { get; set; }

    public int? OFF_MINOR_OTHER { get; set; }

    public int? OFF_SERIOUS_OTHER { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("OFF_TRAIN_INJURIES")]
    public virtual OCCURRENCE OCC { get; set; } = null!;
}

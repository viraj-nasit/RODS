using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class TOTAL_INJURIES
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? TOTAL_FATAL { get; set; }

    public int? TOTAL_SERIOUS { get; set; }

    public int? TOTAL_MINOR { get; set; }

    public int? TOTAL_EMPLOYEE { get; set; }

    public int? TOTAL_PASSENGER { get; set; }

    public int? TOTAL_OTHER { get; set; }

    public int? TOTAL_MOTORIST { get; set; }

    public int? TOTAL_MOTOR_VEH_PASS { get; set; }

    public int? TOTAL_PEDESTRIAN { get; set; }

    public int? TOTAL_TRESPASSER { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("TOTAL_INJURIES")]
    public virtual OCCURRENCE OCC { get; set; } = null!;
}

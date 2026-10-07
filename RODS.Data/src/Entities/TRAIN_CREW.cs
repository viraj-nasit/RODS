using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ", "CREW_SEQ")]
public partial class TRAIN_CREW
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRAIN_SEQ { get; set; }

    [Key]
    public int CREW_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? CREW_NAME { get; set; }

    public int? CREW_QUALIFIED_IND { get; set; }

    public int? CREW_TYPE_ID { get; set; }

    public int? SERVICE_YRS { get; set; }

    public int? IN_POSITION_YRS { get; set; }

    public int? DUTY_CALL_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_TRIP_OVER_TERRITORY_DT { get; set; }

    public int? ON_DUTY_HRS { get; set; }

    public int? IN_OPERATION_HRS { get; set; }

    public int? WORK_LAST_24HRS { get; set; }

    public int? WORK_LAST_3DAYS { get; set; }

    public int? TIME_OF_DAY_IND { get; set; }

    public int? CIRCADIAN_DISRUPTION_IND { get; set; }

    public int? HRS_AWAKE_IND { get; set; }

    public int? QUALITY_OF_SLEEP_IND { get; set; }

    public int? SLEEP_DEBT_IND { get; set; }

    public int? TIME_SINCE_LAST_SLEEP_HRS { get; set; }

    public int? TIME_OF_SLEEP_FROM { get; set; }

    public int? TIME_OF_SLEEP_TO { get; set; }

    [Column(TypeName = "decimal(3, 1)")]
    public decimal? DURATION_OF_SLEEP { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? SLEEP_IN_LAST_72HRS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("CREW_TYPE_ID")]
    [InverseProperty("TRAIN_CREW")]
    public virtual CREW_TYPE_L? CREW_TYPE { get; set; }

    [ForeignKey("DUTY_CALL_ID")]
    [InverseProperty("TRAIN_CREW")]
    public virtual DUTY_CALL_L? DUTY_CALL { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ")]
    [InverseProperty("TRAIN_CREW")]
    public virtual TRAIN TRAIN { get; set; } = null!;
}

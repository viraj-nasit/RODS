using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ")]
public partial class TRAIN_OPERATION
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRAIN_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? MAX_SUBD_SPEED { get; set; }

    public int? APPROX_TRAIN_SPEED { get; set; }

    public int? TSO { get; set; }

    public int? PSO { get; set; }

    public int? EQUIPMENT_RESTRICTION { get; set; }

    public int? DGS { get; set; }

    public int? SIGNAL_IND { get; set; }

    public int? MISC_IND { get; set; }

    public int? EVENT_RECORDER_IND { get; set; }

    public int? RECORDER_WORK_IND { get; set; }

    public int? RECORDER_DOWNLOADED_IND { get; set; }

    public int? COMMUNICATION_RECORDED_IND { get; set; }

    public int? WHISTLE_SOUNDED_IND { get; set; }

    public int? TRAIN_CONTROL_ID { get; set; }

    public int? MAIN_TRACK_AUTHORIZATION_ID { get; set; }

    public int? MOVEMENT_CONTROL_TYPE_ID { get; set; }

    public int? CREW_ORIGIN_ID { get; set; }

    public int? CREW_DESTINATION_ID { get; set; }

    public int? MOTIVE_POWER_CONTROL_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("CREW_DESTINATION_ID")]
    [InverseProperty("TRAIN_OPERATIONCREW_DESTINATION")]
    public virtual STATION_L? CREW_DESTINATION { get; set; }

    [ForeignKey("CREW_ORIGIN_ID")]
    [InverseProperty("TRAIN_OPERATIONCREW_ORIGIN")]
    public virtual STATION_L? CREW_ORIGIN { get; set; }

    [ForeignKey("MAIN_TRACK_AUTHORIZATION_ID")]
    [InverseProperty("TRAIN_OPERATION")]
    public virtual MAIN_TRACK_AUTHORIZATION_L? MAIN_TRACK_AUTHORIZATION { get; set; }

    [ForeignKey("MOTIVE_POWER_CONTROL_ID")]
    [InverseProperty("TRAIN_OPERATION")]
    public virtual MOTIVE_POWER_CONTROL_L? MOTIVE_POWER_CONTROL { get; set; }

    [ForeignKey("MOVEMENT_CONTROL_TYPE_ID")]
    [InverseProperty("TRAIN_OPERATION")]
    public virtual MOVEMENT_CONTROL_TYPE_L? MOVEMENT_CONTROL_TYPE { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ")]
    [InverseProperty("TRAIN_OPERATION")]
    public virtual TRAIN TRAIN { get; set; } = null!;

    [ForeignKey("TRAIN_CONTROL_ID")]
    [InverseProperty("TRAIN_OPERATION")]
    public virtual TRAIN_CONTROL_L? TRAIN_CONTROL { get; set; }
}

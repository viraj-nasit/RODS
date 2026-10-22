using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ")]
public partial class TRAIN
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRAIN_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string TRAIN_NO_NAME { get; set; } = null!;

    public int? TRAIN_TYPE_ID { get; set; }

    public int? TRAIN_OPERATOR_ID { get; set; }

    public int? TIMETABLE_DIR_ID { get; set; }

    public int? NO_CARS { get; set; }

    public int? NO_LOCOMOTIVES { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? LEAD_LOCOMOTIVE_NO { get; set; }

    public int? NO_LOADED_CARS { get; set; }

    public int? NO_EMPTY_CARS { get; set; }

    public int? NO_DG_CARS { get; set; }

    public int? TRAIN_LENGTH_FT { get; set; }

    public int? TRAIN_TONNAGE { get; set; }

    public int? CABOOSE_PRESENT_IND { get; set; }

    public int? DITCHLIGHT_ID { get; set; }

    public int? HEADLIGHT_ID { get; set; }

    public int? TIBS_ID { get; set; }

    public int? SBU_TYPE_ID { get; set; }

    public int? DERAIL_1ST_POSITION { get; set; }

    public int? TRAIN_ORIGIN_ID { get; set; }

    public int? TRAIN_DESTINATION_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("DITCHLIGHT_ID")]
    [InverseProperty("TRAIN")]
    public virtual DITCHLIGHT_L? DITCHLIGHT { get; set; }

    [ForeignKey("HEADLIGHT_ID")]
    [InverseProperty("TRAIN")]
    public virtual HEADLIGHT_L? HEADLIGHT { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("TRAIN")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [InverseProperty("TRAIN")]
    public virtual ON_TRAIN_INJURIES? ON_TRAIN_INJURIES { get; set; }

    [InverseProperty("TRAIN")]
    public virtual ICollection<ROLLING_STOCK> ROLLING_STOCK { get; set; } = new List<ROLLING_STOCK>();

    [ForeignKey("SBU_TYPE_ID")]
    [InverseProperty("TRAIN")]
    public virtual SBU_TYPE_L? SBU_TYPE { get; set; }

    [InverseProperty("TRAIN")]
    public virtual SIGNAL? SIGNAL { get; set; }

    [ForeignKey("TIBS_ID")]
    [InverseProperty("TRAIN")]
    public virtual TIBS_L? TIBS { get; set; }

    [ForeignKey("TIMETABLE_DIR_ID")]
    [InverseProperty("TRAIN")]
    public virtual DIRECTION_L? TIMETABLE_DIR { get; set; }

    [InverseProperty("TRAIN")]
    public virtual ICollection<TRAIN_CREW> TRAIN_CREW { get; set; } = new List<TRAIN_CREW>();

    [ForeignKey("TRAIN_DESTINATION_ID")]
    [InverseProperty("TRAINTRAIN_DESTINATION")]
    public virtual STATION_L? TRAIN_DESTINATION { get; set; }

    [InverseProperty("TRAIN")]
    public virtual TRAIN_OPERATION? TRAIN_OPERATION { get; set; }

    [ForeignKey("TRAIN_OPERATOR_ID")]
    [InverseProperty("TRAIN")]
    public virtual TRAIN_OPERATOR_L? TRAIN_OPERATOR { get; set; }

    [ForeignKey("TRAIN_ORIGIN_ID")]
    [InverseProperty("TRAINTRAIN_ORIGIN")]
    public virtual STATION_L? TRAIN_ORIGIN { get; set; }

    [ForeignKey("TRAIN_TYPE_ID")]
    [InverseProperty("TRAIN")]
    public virtual TRAIN_TYPE_L? TRAIN_TYPE { get; set; }

    [InverseProperty("TRAIN")]
    public virtual ICollection<WAYSIDE_EQUIPMENT> WAYSIDE_EQUIPMENT { get; set; } = new List<WAYSIDE_EQUIPMENT>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[Index("OCC_NO", Name = "UI_OCC_NO", IsUnique = true)]
public partial class OCCURRENCE
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime OCC_DT { get; set; }

    public int OCC_YEAR { get; set; }

    public int? OCC_TIME { get; set; }

    public int? TIMEZONE_ID { get; set; }

    public int CLASS_ID { get; set; }

    public int OCC_TYPE_ID { get; set; }

    public int? NO_TRAIN_INVOLVED { get; set; }

    public int? ACC_INC_TYPE_ID { get; set; }

    public int? ACTIVITY_TYPE_ID { get; set; }

    public int? COLLISION_TYPE_ID { get; set; }

    public int? SUBD_OWNER_ID { get; set; }

    public int? SUBD_NAME_ID { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? SUBD_MILEAGE { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? SUBD_OWNER_ABBREV_ENG { get; set; }

    public int? PROVINCE_ID { get; set; }

    public int? PLACE_ID { get; set; }

    public int? CITY_TOWN_ID { get; set; }

    public int? COLLISION_RISK_IND { get; set; }

    public int? AFTER_DERAIL_IND { get; set; }

    public int? FIRE_IND { get; set; }

    public int? EXPLOSION_IND { get; set; }

    public int? EVACUATION_IND { get; set; }

    public int? FUEL_LOST_IND { get; set; }

    public int? TOT_RS_INVOLVED { get; set; }

    public int? DG_CARS_INVOLVED_IND { get; set; }

    public int? TOT_DG_CARS_INVOLVED { get; set; }

    public int? DG_RELEASED_CAR_IND { get; set; }

    public int? TOT_DG_RELEASED_CAR { get; set; }

    public int? DERAILED_RS_IND { get; set; }

    public int? TOT_DERAILED_RS { get; set; }

    public int? INJURIES_IND { get; set; }

    public int? COMBINATION_IND { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? INITIAL_SUMMARY { get; set; }

    [StringLength(4000)]
    [Unicode(false)]
    public string? CURRENT_SUMMARY { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ENTRY_DT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RELEASE_DT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CLOSEOUT_IIC_DT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CLOSEOUT_HOPOC_DT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CLOSEOUT_REPORT_DT { get; set; }

    public int? IIC_REVIEWED_IND { get; set; }

    public int? HOPOC_REVIEWED_IND { get; set; }

    public int? RECONCILIATOR_REVIEWED_IND { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? OCC_CLASS_RATIONALE { get; set; }

    public int? ACT_COND_IND { get; set; }

    public int? ATIP_APPROVED_IND { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? ATIP_APPROVED_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ATIP_APPROVED_DATE { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? SPUR_NAME { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? SPUR_MILEAGE { get; set; }

    public int? FRA_REPORTABLE_IND { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    public int? REGION_OCC_ID { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? WS_URL { get; set; }

    public int? PRIME_RWY_CAUSE_CODE_ID { get; set; }

    public int? DG_RELEASED_NOT_FROM_DG_CARS_IND { get; set; }

    public int? RUNAWAY_ROLLING_STOCK_IND { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DAILY_RELEASED_DT { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DAILY_RELEASED_BY { get; set; }

    [StringLength(4000)]
    [Unicode(false)]
    public string? RAILWAY_SUMMARY { get; set; }

    public int? WL_DERAIL_IND { get; set; }

    public int? WL_SECUREMENT_IND { get; set; }

    public int? WL_SWITCHING_WITHOUT_AIR_IND { get; set; }

    public int? WL_LOSS_OF_CONTROL_IND { get; set; }

    [ForeignKey("ACC_INC_TYPE_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual ACC_INC_TYPE_L? ACC_INC_TYPE { get; set; }

    [InverseProperty("OCC")]
    public virtual ICollection<ACM_CONTROL> ACM_CONTROL { get; set; } = new List<ACM_CONTROL>();

    [ForeignKey("ACTIVITY_TYPE_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual ACTIVITY_TYPE_L? ACTIVITY_TYPE { get; set; }

    [InverseProperty("OCC")]
    public virtual AWD? AWD { get; set; }

    [ForeignKey("CITY_TOWN_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual CITY_TOWN_L? CITY_TOWN { get; set; }

    [ForeignKey("CLASS_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual CLASS_L CLASS { get; set; } = null!;

    [ForeignKey("COLLISION_TYPE_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual COLLISION_TYPE_L? COLLISION_TYPE { get; set; }

    [InverseProperty("OCC")]
    public virtual ICollection<CONTRIBUTING_CAUSE_CODES> CONTRIBUTING_CAUSE_CODES { get; set; } = new List<CONTRIBUTING_CAUSE_CODES>();

    [InverseProperty("OCC")]
    public virtual CROSSING? CROSSING { get; set; }

    [InverseProperty("OCC")]
    public virtual CROSSING_VEHICLE? CROSSING_VEHICLE { get; set; }

    [InverseProperty("OCC")]
    public virtual ENVIRO_CONDITION? ENVIRO_CONDITION { get; set; }

    [InverseProperty("OCC")]
    public virtual ICollection<EVACUATION_AGENCY> EVACUATION_AGENCY { get; set; } = new List<EVACUATION_AGENCY>();

    [InverseProperty("OCC")]
    public virtual INVESTIGATION_TEAM? INVESTIGATION_TEAM { get; set; }

    [InverseProperty("OCC")]
    public virtual ICollection<MEDICAL_INDIVIDUAL> MEDICAL_INDIVIDUAL { get; set; } = new List<MEDICAL_INDIVIDUAL>();

    [InverseProperty("OCC")]
    public virtual OCC_EVACUATION? OCC_EVACUATION { get; set; }

    [ForeignKey("OCC_TYPE_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual OCC_TYPE_L OCC_TYPE { get; set; } = null!;

    [InverseProperty("OCC")]
    public virtual OFF_TRAIN_INJURIES? OFF_TRAIN_INJURIES { get; set; }

    [ForeignKey("PLACE_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual STATION_L? PLACE { get; set; }

    [ForeignKey("PRIME_RWY_CAUSE_CODE_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual CAUSE_CODE_L? PRIME_RWY_CAUSE_CODE { get; set; }

    [InverseProperty("OCC")]
    public virtual ICollection<PROPERTY_DAMAGE> PROPERTY_DAMAGE { get; set; } = new List<PROPERTY_DAMAGE>();

    [ForeignKey("PROVINCE_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual PROVINCE_L? PROVINCE { get; set; }

    [InverseProperty("OCC")]
    public virtual RAIL? RAIL { get; set; }

    [ForeignKey("REGION_OCC_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual REGION_L? REGION_OCC { get; set; }

    [ForeignKey("SUBD_NAME_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual SUBD_NAME_L? SUBD_NAME { get; set; }

    [ForeignKey("SUBD_OWNER_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual SUBD_OWNER_L? SUBD_OWNER { get; set; }

    [InverseProperty("OCC")]
    public virtual TIE_PLATE? TIE_PLATE { get; set; }

    [ForeignKey("TIMEZONE_ID")]
    [InverseProperty("OCCURRENCE")]
    public virtual TIMEZONE_L? TIMEZONE { get; set; }

    [InverseProperty("OCC")]
    public virtual TOTAL_INJURIES? TOTAL_INJURIES { get; set; }

    [InverseProperty("OCC")]
    public virtual TRACK? TRACK { get; set; }

    [InverseProperty("OCC")]
    public virtual TRACK_GEOMETRY? TRACK_GEOMETRY { get; set; }

    [InverseProperty("OCC")]
    public virtual ICollection<TRAIN> TRAIN { get; set; } = new List<TRAIN>();

    [InverseProperty("OCC")]
    public virtual TRESPASSER? TRESPASSER { get; set; }

    [InverseProperty("OCC")]
    public virtual ICollection<TRESPASSER_LIST> TRESPASSER_LIST { get; set; } = new List<TRESPASSER_LIST>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ", "RS_INITIAL_SEQ")]
public partial class EQUIPMENT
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

    public int? CAR_ORIGIN_ID { get; set; }

    public int? STATION_LAST_CERT_CAR_ID { get; set; }

    public int? SILL_TYPE_ID { get; set; }

    public int? BRAKE_STATION_LAST_TEST_ID { get; set; }

    public int? BRAKE_TEST_TYPE_ID { get; set; }

    public int? BRAKE_BEAM_TYPE_ID { get; set; }

    public int? HANDBRAKE_TYPE_ID { get; set; }

    public int? BRAKE_LOCATION_ID { get; set; }

    public int? DRAFT_GEAR_TYPE_ID { get; set; }

    public int? COUPLER_TYPE_ID { get; set; }

    public int? DRAFT_LOCATION_ID { get; set; }

    public int? TRUCK_HUNTING_IND { get; set; }

    public int? TRUCK_LOCATION_ID { get; set; }

    public int? AXLE_JOURNAL_SIZE_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AXLE_LUBE_DT { get; set; }

    public int? AXLE_LOCATION_ID { get; set; }

    public int? WHEEL_TYPE_ID { get; set; }

    public int? WHEEL_DIAMETER_ID { get; set; }

    public int? WHEEL_CLASS_ID { get; set; }

    public int? WHEEL_LOCATION_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("AXLE_JOURNAL_SIZE_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual JOURNAL_SIZE_L? AXLE_JOURNAL_SIZE { get; set; }

    [ForeignKey("AXLE_LOCATION_ID")]
    [InverseProperty("EQUIPMENTAXLE_LOCATION")]
    public virtual LOCATION_L? AXLE_LOCATION { get; set; }

    [ForeignKey("BRAKE_BEAM_TYPE_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual BRAKE_BEAM_TYPE_L? BRAKE_BEAM_TYPE { get; set; }

    [ForeignKey("BRAKE_LOCATION_ID")]
    [InverseProperty("EQUIPMENTBRAKE_LOCATION")]
    public virtual LOCATION_L? BRAKE_LOCATION { get; set; }

    [ForeignKey("BRAKE_STATION_LAST_TEST_ID")]
    [InverseProperty("EQUIPMENTBRAKE_STATION_LAST_TEST")]
    public virtual STATION_L? BRAKE_STATION_LAST_TEST { get; set; }

    [ForeignKey("BRAKE_TEST_TYPE_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual BRAKE_TEST_TYPE_L? BRAKE_TEST_TYPE { get; set; }

    [ForeignKey("CAR_ORIGIN_ID")]
    [InverseProperty("EQUIPMENTCAR_ORIGIN")]
    public virtual STATION_L? CAR_ORIGIN { get; set; }

    [ForeignKey("COUPLER_TYPE_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual COUPLER_TYPE_L? COUPLER_TYPE { get; set; }

    [ForeignKey("DRAFT_GEAR_TYPE_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual DRAFT_GEAR_TYPE_L? DRAFT_GEAR_TYPE { get; set; }

    [ForeignKey("DRAFT_LOCATION_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual DRAFT_LOCATION_L? DRAFT_LOCATION { get; set; }

    [ForeignKey("HANDBRAKE_TYPE_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual HANDBRAKE_TYPE_L? HANDBRAKE_TYPE { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ")]
    [InverseProperty("EQUIPMENT")]
    public virtual ROLLING_STOCK ROLLING_STOCK { get; set; } = null!;

    [ForeignKey("SILL_TYPE_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual SILL_TYPE_L? SILL_TYPE { get; set; }

    [ForeignKey("STATION_LAST_CERT_CAR_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual STATION_LAST_CERT_CAR_L? STATION_LAST_CERT_CAR { get; set; }

    [ForeignKey("TRUCK_LOCATION_ID")]
    [InverseProperty("EQUIPMENTTRUCK_LOCATION")]
    public virtual LOCATION_L? TRUCK_LOCATION { get; set; }

    [ForeignKey("WHEEL_CLASS_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual WHEEL_CLASS_L? WHEEL_CLASS { get; set; }

    [ForeignKey("WHEEL_DIAMETER_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual WHEEL_DIAMETER_L? WHEEL_DIAMETER { get; set; }

    [ForeignKey("WHEEL_LOCATION_ID")]
    [InverseProperty("EQUIPMENTWHEEL_LOCATION")]
    public virtual LOCATION_L? WHEEL_LOCATION { get; set; }

    [ForeignKey("WHEEL_TYPE_ID")]
    [InverseProperty("EQUIPMENT")]
    public virtual WHEEL_TYPE_L? WHEEL_TYPE { get; set; }
}

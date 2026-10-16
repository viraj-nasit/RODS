using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ", "RS_INITIAL_SEQ")]
public partial class DG_CARGO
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

    public int? NO_DG_PRODUCTS_INVOLVED { get; set; }

    public int? NO_DG_PRODUCTS_RELEASED { get; set; }

    public int? PRODUCT_TYPE_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? QTY_CARRIED { get; set; }

    public int? SHIPPING_TYPE_ID { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? SHIPPER_NAME { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? CONSIGNEE_NAME { get; set; }

    public int? OFFLOAD_IND { get; set; }

    public int? DG_MOVEMENT_AUTHORITY_ID { get; set; }

    public int? SAFETY_MARKINGS_CORRECT_IND { get; set; }

    public int? TANK_SPEC_INIT_ID { get; set; }

    public int? TANK_SPEC_ID { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? TANK_SPECIFICATION { get; set; }

    public int? SILL_TYPE_ID { get; set; }

    public int? INSULATED_IND { get; set; }

    public int? DOC_COMPLETE_IND { get; set; }

    public int? NON_DG_CARGO_ID { get; set; }

    public int? RELEASE_LOCATION_ID { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? RATE_OF_RELEASE { get; set; }

    public int? POSITION_CLOSEST_OCCUPIED { get; set; }

    public int? RELEASE_TYPE_ID { get; set; }

    public int? TANK_DAMAGE_IND { get; set; }

    public int? TANK_LAST_TEST_YR { get; set; }

    public int? TANK_TEST_DUE_YR { get; set; }

    public int? VALVE_LAST_TEST_YR { get; set; }

    public int? VALVE_TEST_DUE_YR { get; set; }

    public int? LEAK_TYPE_ID { get; set; }

    public int? DISCOVERED_BY_ID { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? RATE_OF_LEAKAGE { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("DG_MOVEMENT_AUTHORITY_ID")]
    [InverseProperty("DG_CARGO")]
    public virtual DG_MOVEMENT_AUTHORITY_L? DG_MOVEMENT_AUTHORITY { get; set; }

    [ForeignKey("DISCOVERED_BY_ID")]
    [InverseProperty("DG_CARGO")]
    public virtual DISCOVERED_BY_L? DISCOVERED_BY { get; set; }

    [ForeignKey("LEAK_TYPE_ID")]
    [InverseProperty("DG_CARGOLEAK_TYPE")]
    public virtual RELEASE_TYPE_L? LEAK_TYPE { get; set; }

    [ForeignKey("NON_DG_CARGO_ID")]
    [InverseProperty("DG_CARGO")]
    public virtual NON_DG_CARGO_L? NON_DG_CARGO { get; set; }

    [ForeignKey("PRODUCT_TYPE_ID")]
    [InverseProperty("DG_CARGO")]
    public virtual PRODUCT_TYPE_L? PRODUCT_TYPE { get; set; }

    [ForeignKey("RELEASE_LOCATION_ID")]
    [InverseProperty("DG_CARGO")]
    public virtual DG_RELEASE_LOCATION_L? RELEASE_LOCATION { get; set; }

    [ForeignKey("RELEASE_TYPE_ID")]
    [InverseProperty("DG_CARGORELEASE_TYPE")]
    public virtual RELEASE_TYPE_L? RELEASE_TYPE { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ, RS_INITIAL_SEQ")]
    [InverseProperty("DG_CARGO")]
    public virtual ROLLING_STOCK ROLLING_STOCK { get; set; } = null!;

    [ForeignKey("SHIPPING_TYPE_ID")]
    [InverseProperty("DG_CARGO")]
    public virtual SHIPPING_TYPE_L? SHIPPING_TYPE { get; set; }

    [ForeignKey("SILL_TYPE_ID")]
    [InverseProperty("DG_CARGO")]
    public virtual SILL_TYPE_L? SILL_TYPE { get; set; }

    [ForeignKey("TANK_SPEC_ID")]
    [InverseProperty("DG_CARGO")]
    public virtual TANK_SPEC_L? TANK_SPEC { get; set; }

    [ForeignKey("TANK_SPEC_INIT_ID")]
    [InverseProperty("DG_CARGO")]
    public virtual TANK_SPEC_INIT_L? TANK_SPEC_INIT { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[Keyless]
public partial class vw_RODS_ADV_Query_v2
{
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime OCC_DT { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? Mileage { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? SUMMARY { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Province_EN { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? Accident_Incident_Type_EN { get; set; }

    public int? Fatalities { get; set; }

    public int? Injuries { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? Crossing_TC_NO { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? STREET { get; set; }

    [StringLength(65)]
    [Unicode(false)]
    public string? Nearest_City_Town { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Province_FR { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? Activity_Incident_Type_FR { get; set; }

    public int? Total_Derailed_RS { get; set; }

    public int? Total_DG_Released_Cars { get; set; }

    public int? Total_DG_Cars_Involved { get; set; }

    public int CLASS_ID { get; set; }

    public int OCC_TYPE_ID { get; set; }

    public int? FIRE_IND { get; set; }

    public int? EXPLOSION_IND { get; set; }

    public int? EVACUATION_IND { get; set; }

    public int? DG_CARS_INVOLVED_IND { get; set; }

    public int? FUEL_LOST_IND { get; set; }

    public int? DG_RELEASED_CAR_IND { get; set; }

    public int? DERAILED_RS_IND { get; set; }

    public int? ATIP_APPROVED_IND { get; set; }

    public int? FRA_REPORTABLE_IND { get; set; }

    public int? COLLISION_RISK_IND { get; set; }

    public int? COMBINATION_IND { get; set; }

    public int? ACC_INC_TYPE_ID { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? PROVINCE_ABBREV_ENG { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? PROVINCE_ABBREV_FRE { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? XING_TC_NO { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? Street_name { get; set; }

    public int? STATS_CATEGORY_ID { get; set; }

    public int? COLLISION_TYPE_ID { get; set; }

    public int? DEPLOYED_IND { get; set; }

    public int? AWD_TYPE_ID { get; set; }

    public int? ACTIVITY_TYPE_ID { get; set; }

    public int? SUBD_OWNER_ID { get; set; }

    public int? SUBD_NAME_ID { get; set; }

    public int? PROVINCE_ID { get; set; }

    public int? PLACE_ID { get; set; }

    public int? CITY_TOWN_ID { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? subdName_desc_EN { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? subdName_desc_fre { get; set; }
}

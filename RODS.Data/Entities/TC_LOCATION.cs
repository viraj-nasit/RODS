using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class TC_LOCATION
{
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string TC_XING_NO { get; set; } = null!;

    public int? TC_SUBD_NAME_ID { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string TC_SUBD_NAME { get; set; } = null!;

    [Column(TypeName = "decimal(9, 2)")]
    public decimal SUBD_MILEAGE { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? STREET_NAME { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? SPUR_NAME { get; set; }

    [Column(TypeName = "decimal(9, 2)")]
    public decimal? SPUR_MILEAGE { get; set; }

    public int? TC_AWD_TYPE_ID { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? TC_AWD_TYPE { get; set; }

    public int? ROAD_SPEED { get; set; }

    public int? NO_OF_TRAINS_DAILY { get; set; }

    public int? NO_OF_VEHICLES_DAILY { get; set; }

    public int? NO_OF_SWITCH_MOVEMENTS_DAILY { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }
}

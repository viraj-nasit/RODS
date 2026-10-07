using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class LOCATION_L
{
    [Key]
    public int LOCATION_ID { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(7)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("AXLE_LOCATION")]
    public virtual ICollection<EQUIPMENT> EQUIPMENTAXLE_LOCATION { get; set; } = new List<EQUIPMENT>();

    [InverseProperty("BRAKE_LOCATION")]
    public virtual ICollection<EQUIPMENT> EQUIPMENTBRAKE_LOCATION { get; set; } = new List<EQUIPMENT>();

    [InverseProperty("TRUCK_LOCATION")]
    public virtual ICollection<EQUIPMENT> EQUIPMENTTRUCK_LOCATION { get; set; } = new List<EQUIPMENT>();

    [InverseProperty("WHEEL_LOCATION")]
    public virtual ICollection<EQUIPMENT> EQUIPMENTWHEEL_LOCATION { get; set; } = new List<EQUIPMENT>();
}

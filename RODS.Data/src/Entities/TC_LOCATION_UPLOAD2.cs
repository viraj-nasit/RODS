using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[Keyless]
public partial class TC_LOCATION_UPLOAD2
{
    [StringLength(8)]
    [Unicode(false)]
    public string? TC_XING_NO { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? SUBD_MILEAGE { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? TC_SUBD_NAME { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? SPUR_MILEAGE { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SPUR_NAME { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? STREET_NAME { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? TC_AWD_TYPE { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? ROAD_SPEED { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? NO_OF_F_TRAINS_DAILY { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? NO_OF_P_TRAINS_DAILY { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? NO_OF_SWITCH_MOVEMENTS_DAILY { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? NO_OF_VEHICLES_DAILY { get; set; }
}

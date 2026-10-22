using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[Keyless]
public partial class TC_LOCATION_UPLOAD
{
    [StringLength(10)]
    [Unicode(false)]
    public string? L01_LOCATION_NUMBER { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? U10_SUBDIVISION_ID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? U10_E_NAME { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? L01_MILEAGE_IDENTIFIER { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? L01_SHORT_NAME { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? U09_SPUR_SEQUENCE_ID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? U09_E_NAME { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? U38_WARNING_SIGNAL_TYPE_CODE { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? U38_E_DESCRIPTION { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? L11_SPEED_POSTED_APP_R { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? L12_FREIGHT_TRAINS_DAILY { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? L12_PASSENGER_TRAINS_DAILY { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? L12_SWITCHING_TRAINS_DAILY { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? L13_VEHICLES_DAILY { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? TSB_USER { get; set; }
}

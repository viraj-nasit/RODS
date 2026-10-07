using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[Keyless]
public partial class BULK_IMPORT
{
    public int? ID { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? A_DATE { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? SUBDIV { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? SUBD_NAME { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? OCC_NO { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? MILE1 { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? ACC_TYPE { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? DC_CAR_ACC { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? DC_CAR_LEAK { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? DC_CONSIST { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? DESCRIPTION { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? LOCATION { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? MILE { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? TEMPERATURE { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? TIME { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? TRACK { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? TRACK_DAMAG { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? TRAINID { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? TRAIN_TYPE { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? WEATHER { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? CAR_EMPTY { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? CAR_LOADED { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? CARS { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? LOCOMOTIVE { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? OTHER_RS { get; set; }

    public int? BATCH_NUMBER { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? PROV { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? OCC_TYPE { get; set; }
}

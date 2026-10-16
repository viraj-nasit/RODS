using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[Keyless]
public partial class UPDATE_CAUSES
{
    public int? ID_COL { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? OCC_NO { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? PRIMARY_CAUSE_CODE { get; set; }

    public int? PRIMARY_CAUSE_ID { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? CONTRIB_CAUSE_CODE { get; set; }

    public int? CONTRIB_CAUSE_ID { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? OCC_UPDATED { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UPDATE_DESC { get; set; }
}

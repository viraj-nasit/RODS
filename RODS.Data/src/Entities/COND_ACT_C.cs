using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[Keyless]
public partial class COND_ACT_C
{
    [StringLength(8)]
    [Unicode(false)]
    public string? OCC_NO_ { get; set; }

    public int? LEVEL_1_ { get; set; }

    public int? LEVEL_2 { get; set; }

    public int? LEVEL_3 { get; set; }

    public int? LEVEL_4 { get; set; }

    public int? MODIFIER { get; set; }

    public int? LEVEL_1A { get; set; }

    public int? LEVEL_2A { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[Keyless]
public partial class DG_COND_C
{
    public int? LEAK_LOC_ID { get; set; }

    public int? CONDITION_TYPE_ID1 { get; set; }

    public int? CONDITION_TYPE_ID2 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[Keyless]
public partial class AUDIT_RODS
{
    [Column(TypeName = "datetime")]
    public DateTime? EVENT_DTT { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? EVENT_TABLE { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? EVENT_COLUMN { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? EVENT_USER { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? EVENT { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? OLD_VALUE { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? NEW_VALUE { get; set; }
}

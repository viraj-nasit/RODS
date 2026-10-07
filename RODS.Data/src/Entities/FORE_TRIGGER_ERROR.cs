using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[Keyless]
public partial class FORE_TRIGGER_ERROR
{
    [StringLength(30)]
    [Unicode(false)]
    public string? FORE_TABLE { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? INSERT_STATEMENT { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ERROR_MESSAGE { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TRIGGER_DATE { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? TRIGGER_USER { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }
}

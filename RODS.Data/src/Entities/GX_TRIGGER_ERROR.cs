using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[Keyless]
public partial class GX_TRIGGER_ERROR
{
    [Column(TypeName = "datetime")]
    public DateTime? TRIGGER_DATE { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? TRIGGER_USER { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? OCC_NO { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ERROR_MESSAGE { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }
}

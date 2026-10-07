using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class ATIP_VERSION_LOG
{
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string VERSION { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? CREATE_DATE { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RELEASE_DATE { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? VERSION_INFO { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }
}

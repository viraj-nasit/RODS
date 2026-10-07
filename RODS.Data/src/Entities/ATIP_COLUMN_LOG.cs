using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("TABLE_NAME", "COLUMN_ID", "VERSION")]
public partial class ATIP_COLUMN_LOG
{
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string TABLE_NAME { get; set; } = null!;

    [Key]
    public int COLUMN_ID { get; set; }

    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string VERSION { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? COLUMN_NAME { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OPERATION_DATE { get; set; }

    public int? CURRENT_TC_ACCESS { get; set; }

    public int? NO_TC_ACCESS { get; set; }

    public int? FUTURE_TC_ACCESS_PERSONAL { get; set; }

    public int? FUTURE_TC_ACCESS_OTHER { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? RELEASE_TO_PUBLIC { get; set; }

    [StringLength(4000)]
    [Unicode(false)]
    public string? COMMENTS { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }
}

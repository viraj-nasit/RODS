using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("FLAG_TYPE_ID", "FLAG_SET_DTT")]
public partial class TIIMS_UPDATE_FLAGS
{
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string FLAG_TYPE_ID { get; set; } = null!;

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime FLAG_SET_DTT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FLAG_REMOVED_DTT { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }
}

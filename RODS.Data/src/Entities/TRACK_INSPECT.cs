using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRACK_INSPECT_SEQ")]
public partial class TRACK_INSPECT
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRACK_INSPECT_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? TRACK_INSPECT_TYPE_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TRACK_INSPECT_DT { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("TRACK_INSPECT")]
    public virtual TRACK OCC { get; set; } = null!;

    [ForeignKey("TRACK_INSPECT_TYPE_ID")]
    [InverseProperty("TRACK_INSPECT")]
    public virtual TRACK_INSPECT_TYPE_L? TRACK_INSPECT_TYPE { get; set; }
}

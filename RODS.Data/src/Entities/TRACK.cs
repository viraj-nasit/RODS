using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class TRACK
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? TRACK_NO_NAME { get; set; }

    public int? NO_TRACKS_INVOLVED { get; set; }

    public int? TRACK_TYPE_ID { get; set; }

    public int? YARD_TYPE_ID { get; set; }

    public int? YARD_NAME_ID { get; set; }

    public int? YARD_OWNER_ID { get; set; }

    public int? TRACK_OWNER_ID { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? SPUR_MILEAGE { get; set; }

    public int? TRACK_INSPECT_IND { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("TRACK")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [InverseProperty("OCC")]
    public virtual ICollection<TRACK_INSPECT> TRACK_INSPECT { get; set; } = new List<TRACK_INSPECT>();

    [ForeignKey("TRACK_OWNER_ID")]
    [InverseProperty("TRACK")]
    public virtual TRACK_OWNER_L? TRACK_OWNER { get; set; }

    [ForeignKey("TRACK_TYPE_ID")]
    [InverseProperty("TRACK")]
    public virtual TRACK_TYPE_L? TRACK_TYPE { get; set; }

    [ForeignKey("YARD_NAME_ID")]
    [InverseProperty("TRACK")]
    public virtual YARD_NAME_L? YARD_NAME { get; set; }

    [ForeignKey("YARD_OWNER_ID")]
    [InverseProperty("TRACK")]
    public virtual YARD_OWNER_L? YARD_OWNER { get; set; }

    [ForeignKey("YARD_TYPE_ID")]
    [InverseProperty("TRACK")]
    public virtual YARD_TYPE_L? YARD_TYPE { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class BALLAST_TYPE_L
{
    [Key]
    public int BALLAST_TYPE_ID { get; set; }

    [StringLength(14)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(14)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("BALLAST_TYPE")]
    public virtual ICollection<TRACK_GEOMETRY> TRACK_GEOMETRY { get; set; } = new List<TRACK_GEOMETRY>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class TRACK_TYPE_L
{
    [Key]
    public int TRACK_TYPE_ID { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("TRACK_TYPE")]
    public virtual ICollection<TRACK> TRACK { get; set; } = new List<TRACK>();
}

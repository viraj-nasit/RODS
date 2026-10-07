using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class HEADLIGHT_L
{
    [Key]
    public int HEADLIGHT_ID { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(6)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("HEADLIGHT")]
    public virtual ICollection<TRAIN> TRAIN { get; set; } = new List<TRAIN>();
}

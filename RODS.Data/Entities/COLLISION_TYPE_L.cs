using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class COLLISION_TYPE_L
{
    [Key]
    public int COLLISION_TYPE_ID { get; set; }

    [StringLength(38)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(38)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("COLLISION_TYPE")]
    public virtual ICollection<OCCURRENCE> OCCURRENCE { get; set; } = new List<OCCURRENCE>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class DAMAGE_LEVEL_L
{
    [Key]
    public int DAMAGE_LEVEL_ID { get; set; }

    [StringLength(9)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(9)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("DAMAGE_LEVEL")]
    public virtual ICollection<PROPERTY_DAMAGE> PROPERTY_DAMAGE { get; set; } = new List<PROPERTY_DAMAGE>();
}

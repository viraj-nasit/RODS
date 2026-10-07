using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class SKY_CONDITION_L
{
    [Key]
    public int SKY_CONDITION_ID { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(16)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("SKY_CONDITION")]
    public virtual ICollection<ENVIRO_CONDITION> ENVIRO_CONDITION { get; set; } = new List<ENVIRO_CONDITION>();
}

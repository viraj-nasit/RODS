using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class PRECIPITATION_INTENSITY_L
{
    [Key]
    public int PRECIPITATION_INTENSITY_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(8)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("PRECIPITATION_INTENSITY")]
    public virtual ICollection<ENVIRO_CONDITION> ENVIRO_CONDITION { get; set; } = new List<ENVIRO_CONDITION>();
}

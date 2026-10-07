using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class RAIL_MANUFACTURER_L
{
    [Key]
    public int RAIL_MANUFACTURER_ID { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("RAIL_MANUFACTURER")]
    public virtual ICollection<RAIL> RAIL { get; set; } = new List<RAIL>();
}

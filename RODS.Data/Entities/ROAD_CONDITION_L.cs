using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class ROAD_CONDITION_L
{
    [Key]
    public int ROAD_CONDITION_ID { get; set; }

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

    [InverseProperty("ROAD_CONDITION")]
    public virtual ICollection<CROSSING_VEHICLE> CROSSING_VEHICLE { get; set; } = new List<CROSSING_VEHICLE>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class XING_ROAD_APPROACH_L
{
    [Key]
    public int XING_ROAD_APPROACH_ID { get; set; }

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

    [InverseProperty("XING_ROAD_APPROACH")]
    public virtual ICollection<CROSSING> CROSSING { get; set; } = new List<CROSSING>();
}

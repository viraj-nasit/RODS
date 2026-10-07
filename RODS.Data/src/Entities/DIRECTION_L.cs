using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class DIRECTION_L
{
    [Key]
    public int DIRECTION_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("VEHICLE_DIRECTION")]
    public virtual ICollection<CROSSING_VEHICLE> CROSSING_VEHICLE { get; set; } = new List<CROSSING_VEHICLE>();

    [InverseProperty("TIMETABLE_DIR")]
    public virtual ICollection<TRAIN> TRAIN { get; set; } = new List<TRAIN>();
}

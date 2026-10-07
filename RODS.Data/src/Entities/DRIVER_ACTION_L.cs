using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class DRIVER_ACTION_L
{
    [Key]
    public int DRIVER_ACTION_ID { get; set; }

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

    [InverseProperty("DRIVER_ACTION")]
    public virtual ICollection<CROSSING_VEHICLE> CROSSING_VEHICLE { get; set; } = new List<CROSSING_VEHICLE>();
}

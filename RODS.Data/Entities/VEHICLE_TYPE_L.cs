using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class VEHICLE_TYPE_L
{
    [Key]
    public int VEHICLE_TYPE_ID { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(25)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("VEHICLE_TYPE")]
    public virtual ICollection<CROSSING_VEHICLE> CROSSING_VEHICLE { get; set; } = new List<CROSSING_VEHICLE>();

    [InverseProperty("VEHICLE_TYPE")]
    public virtual ICollection<TRESPASSER> TRESPASSER { get; set; } = new List<TRESPASSER>();
}

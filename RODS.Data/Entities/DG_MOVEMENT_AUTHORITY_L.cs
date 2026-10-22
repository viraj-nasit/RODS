using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class DG_MOVEMENT_AUTHORITY_L
{
    [Key]
    public int DG_MOVEMENT_AUTHORITY_ID { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(35)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("DG_MOVEMENT_AUTHORITY")]
    public virtual ICollection<DG_CARGO> DG_CARGO { get; set; } = new List<DG_CARGO>();
}

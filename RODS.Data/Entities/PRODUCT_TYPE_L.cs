using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class PRODUCT_TYPE_L
{
    [Key]
    public int PRODUCT_TYPE_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? DG_CLASS { get; set; }

    [StringLength(110)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(110)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? UNNA_NO { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("PRODUCT_TYPE")]
    public virtual ICollection<CROSSING_VEHICLE> CROSSING_VEHICLE { get; set; } = new List<CROSSING_VEHICLE>();

    [InverseProperty("PRODUCT_TYPE")]
    public virtual ICollection<DG_CARGO> DG_CARGO { get; set; } = new List<DG_CARGO>();
}

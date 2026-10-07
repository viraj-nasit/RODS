using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class SHIPPING_TYPE_L
{
    [Key]
    public int SHIPPING_TYPE_ID { get; set; }

    [StringLength(17)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(17)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("SHIPPING_TYPE")]
    public virtual ICollection<DG_CARGO> DG_CARGO { get; set; } = new List<DG_CARGO>();
}

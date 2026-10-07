using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class HWY_SIGN_TYPE_L
{
    [Key]
    public int HWY_SIGN_TYPE_ID { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(25)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int? STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("HWY_SIGN_TYPE")]
    public virtual ICollection<CROSSING> CROSSING { get; set; } = new List<CROSSING>();
}

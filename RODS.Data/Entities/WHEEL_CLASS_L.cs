using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class WHEEL_CLASS_L
{
    [Key]
    public int WHEEL_CLASS_ID { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(7)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("WHEEL_CLASS")]
    public virtual ICollection<EQUIPMENT> EQUIPMENT { get; set; } = new List<EQUIPMENT>();
}

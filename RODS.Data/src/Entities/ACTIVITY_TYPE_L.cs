using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class ACTIVITY_TYPE_L
{
    [Key]
    public int ACTIVITY_TYPE_ID { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(26)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("ACTIVITY_TYPE")]
    public virtual ICollection<OCCURRENCE> OCCURRENCE { get; set; } = new List<OCCURRENCE>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class EASE_OF_EGRESS_L
{
    [Key]
    public int EASE_OF_EGRESS_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("EASE_OF_EGRESS")]
    public virtual ICollection<RS_EVACUATION> RS_EVACUATION { get; set; } = new List<RS_EVACUATION>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class EGRESS_DIFFICULT_L
{
    [Key]
    public int EGRESS_DIFFICULT_ID { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("EGRESS_DIFFICULT")]
    public virtual ICollection<RS_EVACUATION> RS_EVACUATION { get; set; } = new List<RS_EVACUATION>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class EGRESS_ROUTE_TYPE_L
{
    [Key]
    public int EGRESS_ROUTE_TYPE_ID { get; set; }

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

    [InverseProperty("EGRESS_ROUTE_TYPE")]
    public virtual ICollection<RS_EVACUATION> RS_EVACUATION { get; set; } = new List<RS_EVACUATION>();
}

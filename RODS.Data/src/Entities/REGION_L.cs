using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class REGION_L
{
    [Key]
    public int REGION_ID { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("SUBMITTED_BY")]
    public virtual ICollection<DI_DEFICIENCY_IDENT> DI_DEFICIENCY_IDENT { get; set; } = new List<DI_DEFICIENCY_IDENT>();

    [InverseProperty("REGION")]
    public virtual ICollection<INVESTIGATION_TEAM> INVESTIGATION_TEAM { get; set; } = new List<INVESTIGATION_TEAM>();

    [InverseProperty("REGION_OCC")]
    public virtual ICollection<OCCURRENCE> OCCURRENCE { get; set; } = new List<OCCURRENCE>();
}

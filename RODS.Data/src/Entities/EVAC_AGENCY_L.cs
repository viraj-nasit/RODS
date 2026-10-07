using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class EVAC_AGENCY_L
{
    [Key]
    public int EVAC_AGENCY_ID { get; set; }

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

    [InverseProperty("AGENCY_INVOLVED")]
    public virtual ICollection<EVACUATION_AGENCY> EVACUATION_AGENCY { get; set; } = new List<EVACUATION_AGENCY>();

    [InverseProperty("EVAC_INITIATED_BY")]
    public virtual ICollection<OCC_EVACUATION> OCC_EVACUATIONEVAC_INITIATED_BY { get; set; } = new List<OCC_EVACUATION>();

    [InverseProperty("INITIAL_AGENCY")]
    public virtual ICollection<OCC_EVACUATION> OCC_EVACUATIONINITIAL_AGENCY { get; set; } = new List<OCC_EVACUATION>();
}

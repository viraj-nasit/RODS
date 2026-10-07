using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class OCC_EVACUATION
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? NO_EVACUATED { get; set; }

    public int? EVAC_INITIATED_BY_ID { get; set; }

    public int? INITIAL_AGENCY_ID { get; set; }

    public int? EVAC_RADIUS_FT { get; set; }

    public int? EVAC_INJURIES_IND { get; set; }

    public int? NO_EVAC_INJURIES { get; set; }

    public int? COMMAND_POST_IND { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? ACTION_DESCRIPTION { get; set; }

    [ForeignKey("EVAC_INITIATED_BY_ID")]
    [InverseProperty("OCC_EVACUATIONEVAC_INITIATED_BY")]
    public virtual EVAC_AGENCY_L? EVAC_INITIATED_BY { get; set; }

    [ForeignKey("INITIAL_AGENCY_ID")]
    [InverseProperty("OCC_EVACUATIONINITIAL_AGENCY")]
    public virtual EVAC_AGENCY_L? INITIAL_AGENCY { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("OCC_EVACUATION")]
    public virtual OCCURRENCE OCC { get; set; } = null!;
}

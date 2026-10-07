using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "AGENCY_INVOLVED_SEQ")]
public partial class EVACUATION_AGENCY
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int AGENCY_INVOLVED_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int AGENCY_INVOLVED_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("AGENCY_INVOLVED_ID")]
    [InverseProperty("EVACUATION_AGENCY")]
    public virtual EVAC_AGENCY_L AGENCY_INVOLVED { get; set; } = null!;

    [ForeignKey("OCC_ID")]
    [InverseProperty("EVACUATION_AGENCY")]
    public virtual OCCURRENCE OCC { get; set; } = null!;
}

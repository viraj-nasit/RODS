using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class OTHER_REPORTS_RECEIVED_L
{
    [Key]
    public int OTHER_REPORTS_RECEIVED_ID { get; set; }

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

    [InverseProperty("OTHER_REPORTS_RECEIVED")]
    public virtual ICollection<INVESTIGATION_TEAM> INVESTIGATION_TEAM { get; set; } = new List<INVESTIGATION_TEAM>();
}

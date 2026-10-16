using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class SC_TRACKING_L
{
    [Key]
    public int SC_TRACKING_ID { get; set; }

    public int? STATUS_TRIGGER_ID { get; set; }

    public int? STATUS { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DESC_ENG { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("SC_TRACKING")]
    public virtual ICollection<DI_SC_TRACKING> DI_SC_TRACKING { get; set; } = new List<DI_SC_TRACKING>();

    [ForeignKey("STATUS_TRIGGER_ID")]
    [InverseProperty("SC_TRACKING_L")]
    public virtual STATUS_L? STATUS_TRIGGER { get; set; }
}

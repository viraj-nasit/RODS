using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class DI_TRACKING_L
{
    [Key]
    public int DI_TRACKING_ID { get; set; }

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

    [InverseProperty("DI_TRACKING")]
    public virtual ICollection<DI_TRACKING_TRANS> DI_TRACKING_TRANS { get; set; } = new List<DI_TRACKING_TRANS>();
}

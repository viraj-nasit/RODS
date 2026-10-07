using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class STATUS_L
{
    [Key]
    public int STATUS_TRIGGER_ID { get; set; }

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

    [InverseProperty("DI_TRACKING_STATUS")]
    public virtual ICollection<DI_DEFICIENCY_IDENT> DI_DEFICIENCY_IDENT { get; set; } = new List<DI_DEFICIENCY_IDENT>();

    [InverseProperty("STATUS_TRIGGER")]
    public virtual ICollection<SC_TRACKING_L> SC_TRACKING_L { get; set; } = new List<SC_TRACKING_L>();
}

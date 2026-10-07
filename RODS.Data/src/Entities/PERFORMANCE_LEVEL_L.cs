using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class PERFORMANCE_LEVEL_L
{
    [Key]
    public int PERFORMANCE_LEVEL_ID { get; set; }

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

    [InverseProperty("PERFORMANCE_LEVEL")]
    public virtual ICollection<ACM_UNSAFE_ACT> ACM_UNSAFE_ACT { get; set; } = new List<ACM_UNSAFE_ACT>();

    [InverseProperty("PERFORMANCE_LEVEL")]
    public virtual ICollection<ERROR_PERFORMANCE_XRF> ERROR_PERFORMANCE_XRF { get; set; } = new List<ERROR_PERFORMANCE_XRF>();

    [InverseProperty("PERFORMANCE_LEVEL")]
    public virtual ICollection<PERFORMANCE_FAILURE_XRF> PERFORMANCE_FAILURE_XRF { get; set; } = new List<PERFORMANCE_FAILURE_XRF>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class CAR_LOAD_STATUS_L
{
    [Key]
    public int CAR_LOAD_STATUS_ID { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(7)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("CAR_LOAD_STATUS")]
    public virtual ICollection<ROLLING_STOCK> ROLLING_STOCK { get; set; } = new List<ROLLING_STOCK>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class SIGNAL_APPLICATION_L
{
    [Key]
    public int SIGNAL_APPLICATION_ID { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("SIGNAL_APPLICATION")]
    public virtual ICollection<SIGNAL> SIGNAL { get; set; } = new List<SIGNAL>();
}

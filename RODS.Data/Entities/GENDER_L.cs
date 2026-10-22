using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class GENDER_L
{
    [Key]
    public int GENDER_ID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("GENDER")]
    public virtual ICollection<CROSSING_VEHICLE> CROSSING_VEHICLE { get; set; } = new List<CROSSING_VEHICLE>();

    [InverseProperty("TRESPASSER_GENDER")]
    public virtual ICollection<TRESPASSER_LIST> TRESPASSER_LIST { get; set; } = new List<TRESPASSER_LIST>();
}

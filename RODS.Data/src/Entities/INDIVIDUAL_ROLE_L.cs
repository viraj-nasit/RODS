using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class INDIVIDUAL_ROLE_L
{
    [Key]
    public int INDIVIDUAL_ROLE_ID { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string CATEGORY_ENG { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? CATEGORY_FRE { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("INDIVIDUAL_ROLE")]
    public virtual ICollection<MEDICAL_INDIVIDUAL> MEDICAL_INDIVIDUAL { get; set; } = new List<MEDICAL_INDIVIDUAL>();
}

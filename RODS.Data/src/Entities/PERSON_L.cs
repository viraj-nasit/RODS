using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class PERSON_L
{
    [Key]
    public int PERSON_ID { get; set; }

    public int? STATUS { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DESC_ENG { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? CATEGORY_ENG { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? CATEGORY_FRE { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("PERSON")]
    public virtual ICollection<ACM_UNSAFE_ACT> ACM_UNSAFE_ACT { get; set; } = new List<ACM_UNSAFE_ACT>();
}

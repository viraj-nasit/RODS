using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class PART_NAME_L
{
    [Key]
    public int PART_NAME_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CATEGORY_ENG { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CATEGORY_FRE { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("PART_NAME")]
    public virtual ICollection<COMPONENT> COMPONENT { get; set; } = new List<COMPONENT>();
}

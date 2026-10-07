using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class STATS_CATEGORY_L
{
    [Key]
    public int STATS_CATEGORY_ID { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("STATS_CATEGORY")]
    public virtual ICollection<ACC_INC_TYPE_L> ACC_INC_TYPE_L { get; set; } = new List<ACC_INC_TYPE_L>();
}

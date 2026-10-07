using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class ACC_INC_TYPE_L
{
    [Key]
    public int ACC_INC_TYPE_ID { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    public int STATS_CATEGORY_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("ACC_INC_TYPE")]
    public virtual ICollection<OCCURRENCE> OCCURRENCE { get; set; } = new List<OCCURRENCE>();

    [ForeignKey("STATS_CATEGORY_ID")]
    [InverseProperty("ACC_INC_TYPE_L")]
    public virtual STATS_CATEGORY_L STATS_CATEGORY { get; set; } = null!;
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class CONSTRUCTION_MATERIAL_L
{
    [Key]
    public int CONSTRUCTION_MATERIAL_ID { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("CONSTRUCTION_MATERIAL")]
    public virtual ICollection<CRASHWORTHINESS> CRASHWORTHINESS { get; set; } = new List<CRASHWORTHINESS>();
}

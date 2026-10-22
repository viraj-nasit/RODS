using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class SUBD_OWNER_L
{
    [Key]
    public int SUBD_OWNER_ID { get; set; }

    [StringLength(45)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(45)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string SUBD_OWNER_ABBREV_ENG { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string? SUBD_OWNER_ABBREV_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("SUBD_OWNER")]
    public virtual ICollection<OCCURRENCE> OCCURRENCE { get; set; } = new List<OCCURRENCE>();

    [InverseProperty("SUBD_OWNER")]
    public virtual ICollection<SUBD_NAME_L> SUBD_NAME_L { get; set; } = new List<SUBD_NAME_L>();
}

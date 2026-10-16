using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class SUBD_NAME_L
{
    [Key]
    public int SUBD_NAME_ID { get; set; }

    public int SUBD_OWNER_ID { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal SUBD_START_MILE { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal SUBD_END_MILE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("SUBD_NAME")]
    public virtual ICollection<OCCURRENCE> OCCURRENCE { get; set; } = new List<OCCURRENCE>();

    [ForeignKey("SUBD_OWNER_ID")]
    [InverseProperty("SUBD_NAME_L")]
    public virtual SUBD_OWNER_L SUBD_OWNER { get; set; } = null!;
}

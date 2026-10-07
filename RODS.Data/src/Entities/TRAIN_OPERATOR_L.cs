using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class TRAIN_OPERATOR_L
{
    [Key]
    public int TRAIN_OPERATOR_ID { get; set; }

    [StringLength(45)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(45)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("TRAIN_OPERATOR")]
    public virtual ICollection<TRAIN> TRAIN { get; set; } = new List<TRAIN>();
}

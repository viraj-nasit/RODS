using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class MOVEMENT_CONTROL_TYPE_L
{
    [Key]
    public int MOVEMENT_CONTROL_TYPE_ID { get; set; }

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

    [InverseProperty("MOVEMENT_CONTROL_TYPE")]
    public virtual ICollection<TRAIN_OPERATION> TRAIN_OPERATION { get; set; } = new List<TRAIN_OPERATION>();
}

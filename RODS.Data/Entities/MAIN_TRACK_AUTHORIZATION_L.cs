using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class MAIN_TRACK_AUTHORIZATION_L
{
    [Key]
    public int MAIN_TRACK_AUTHORIZATION_ID { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("MAIN_TRACK_AUTHORIZATION")]
    public virtual ICollection<TRAIN_OPERATION> TRAIN_OPERATION { get; set; } = new List<TRAIN_OPERATION>();
}

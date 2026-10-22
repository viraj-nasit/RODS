using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class DUTY_CALL_L
{
    [Key]
    public int DUTY_CALL_ID { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("DUTY_CALL")]
    public virtual ICollection<TRAIN_CREW> TRAIN_CREW { get; set; } = new List<TRAIN_CREW>();
}

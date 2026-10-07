using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class CAUSE_CODE_L_BAK_FRA_CODE_NEW
{
    [Key]
    public int CAUSE_CODE_ID { get; set; }

    public int? CAUSE_CODE_PARENT_ID { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? DESC_ENG { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? FRA_CODE { get; set; }

    public int? STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }
}

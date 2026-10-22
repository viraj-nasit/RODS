using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class CAUSE_CODE_L_MARCH27
{
    [Key]
    public int CAUSE_CODE_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? FRA_CODE { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? FRA_CODE_NEW { get; set; }
}

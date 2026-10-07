using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class GXTrigger
{
    [Key]
    public int TransactionID { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public DateOnly OCC_DATE { get; set; }

    public int OCC_CLASS { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string FISCAL_YEAR { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime TransactionDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ProcessedDateTime { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class DI_SUPPORTING_INFO
{
    [Key]
    public int DI_ID { get; set; }

    [StringLength(8)]
    public string? DI_NO { get; set; }

    public int OCC_ID { get; set; }

    [Unicode(false)]
    public string? SUPPORT_INFO { get; set; }

    [StringLength(10)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("DI_ID")]
    [InverseProperty("DI_SUPPORTING_INFO")]
    public virtual DI_DEFICIENCY_IDENT DI { get; set; } = null!;
}

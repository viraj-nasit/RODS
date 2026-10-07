using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "OTHER_REPORTS_RECEIVED_ID")]
public partial class INVEST_TEAM_OTHER_RPT
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [Key]
    public int OTHER_REPORTS_RECEIVED_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("INVEST_TEAM_OTHER_RPT")]
    public virtual INVESTIGATION_TEAM OCC { get; set; } = null!;
}

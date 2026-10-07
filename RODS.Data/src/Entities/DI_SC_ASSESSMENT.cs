using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("DI_ID", "SC_ID", "ASSESS_SEQ")]
public partial class DI_SC_ASSESSMENT
{
    [Key]
    public int SC_ID { get; set; }

    [Key]
    public int DI_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? DI_NO { get; set; }

    [Key]
    public int ASSESS_SEQ { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ASSESS_DATE { get; set; }

    public int? ASSESSMENT_ID { get; set; }

    public int? RECOMMEND_STATUS_ID { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? RE_ASSESSMENT_TEXT { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("ASSESSMENT_ID")]
    [InverseProperty("DI_SC_ASSESSMENT")]
    public virtual ASSESSMENT_L? ASSESSMENT { get; set; }

    [ForeignKey("DI_ID, SC_ID")]
    [InverseProperty("DI_SC_ASSESSMENT")]
    public virtual DI_SC DI_SC { get; set; } = null!;

    [InverseProperty("DI_SC_ASSESSMENT")]
    public virtual DI_SC_ASSESSMENT_TEXT? DI_SC_ASSESSMENT_TEXT { get; set; }

    [ForeignKey("RECOMMEND_STATUS_ID")]
    [InverseProperty("DI_SC_ASSESSMENT")]
    public virtual RECOMMEND_STATUS_L? RECOMMEND_STATUS { get; set; }
}

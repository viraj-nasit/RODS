using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("DI_ID", "SC_ID", "ASSESS_SEQ")]
public partial class DI_SC_ASSESSMENT_TEXT
{
    [Key]
    public int SC_ID { get; set; }

    [Key]
    public int DI_ID { get; set; }

    [Key]
    public int ASSESS_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? DI_NO { get; set; }

    public byte[]? ASSESS_TEXT { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("DI_ID, SC_ID, ASSESS_SEQ")]
    [InverseProperty("DI_SC_ASSESSMENT_TEXT")]
    public virtual DI_SC_ASSESSMENT DI_SC_ASSESSMENT { get; set; } = null!;
}

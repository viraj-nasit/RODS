using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class AWD
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? AWD_TYPE_ID { get; set; }

    public int? AWD_WORK_IND { get; set; }

    public int? AWD_ALIGNMENT_IND { get; set; }

    public int? AWD_TIME_OK_IND { get; set; }

    public int? AWD_FEATURE_ID { get; set; }

    public int? AWD_DESIGN_SPEED { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AWD_TEST_DT { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("AWD_FEATURE_ID")]
    [InverseProperty("AWD")]
    public virtual AWD_FEATURE_L? AWD_FEATURE { get; set; }

    [ForeignKey("AWD_TYPE_ID")]
    [InverseProperty("AWD")]
    public virtual AWD_TYPE_L? AWD_TYPE { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("AWD")]
    public virtual OCCURRENCE OCC { get; set; } = null!;
}

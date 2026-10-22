using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRESPASSER_SEQ")]
public partial class TRESPASSER_LIST
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRESPASSER_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? TRESPASSER_AGE { get; set; }

    public int? TRESPASSER_GENDER_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("TRESPASSER_LIST")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [ForeignKey("TRESPASSER_GENDER_ID")]
    [InverseProperty("TRESPASSER_LIST")]
    public virtual GENDER_L? TRESPASSER_GENDER { get; set; }
}

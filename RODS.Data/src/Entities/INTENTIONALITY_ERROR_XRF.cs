using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("INTENTIONALITY_ID", "ERROR_TYPE_ID")]
public partial class INTENTIONALITY_ERROR_XRF
{
    [Key]
    public int INTENTIONALITY_ID { get; set; }

    [Key]
    public int ERROR_TYPE_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("ERROR_TYPE_ID")]
    [InverseProperty("INTENTIONALITY_ERROR_XRF")]
    public virtual ERROR_TYPE_L ERROR_TYPE { get; set; } = null!;

    [ForeignKey("INTENTIONALITY_ID")]
    [InverseProperty("INTENTIONALITY_ERROR_XRF")]
    public virtual INTENTIONALITY_L INTENTIONALITY { get; set; } = null!;
}

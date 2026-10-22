using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "TRAIN_SEQ")]
public partial class ON_TRAIN_INJURIES
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int TRAIN_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? ON_FATAL_EMPLOYEE { get; set; }

    public int? ON_MINOR_EMPLOYEE { get; set; }

    public int? ON_SERIOUS_EMPLOYEE { get; set; }

    public int? ON_FATAL_PASSENGER { get; set; }

    public int? ON_MINOR_PASSENGER { get; set; }

    public int? ON_SERIOUS_PASSENGER { get; set; }

    public int? ON_FATAL_OTHER { get; set; }

    public int? ON_MINOR_OTHER { get; set; }

    public int? ON_SERIOUS_OTHER { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("OCC_ID, TRAIN_SEQ")]
    [InverseProperty("ON_TRAIN_INJURIES")]
    public virtual TRAIN TRAIN { get; set; } = null!;
}

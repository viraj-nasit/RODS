using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("DI_ID", "SC_ID")]
public partial class DI_SC
{
    [Key]
    public int DI_ID { get; set; }

    [Key]
    public int SC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? DI_NO { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? SC_TITLE { get; set; }

    public int? SC_TYPE_ID { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? SC_NO { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? OCC_NO { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string? SC_RECOMMEND_NO { get; set; }

    [StringLength(400)]
    [Unicode(false)]
    public string? SC_RECOMMENDATION { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? SC_RESPONSE_SUMMARY { get; set; }

    public int? SC_ACCEPT_SD_ID { get; set; }

    public int? SC_TRACKING_STATUS_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("DI_ID")]
    [InverseProperty("DI_SC")]
    public virtual DI_DEFICIENCY_IDENT DI { get; set; } = null!;

    [InverseProperty("DI_SC")]
    public virtual ICollection<DI_SC_ASSESSMENT> DI_SC_ASSESSMENT { get; set; } = new List<DI_SC_ASSESSMENT>();

    [InverseProperty("DI_SC")]
    public virtual DI_SC_ISSUED? DI_SC_ISSUED { get; set; }

    [InverseProperty("DI_SC")]
    public virtual DI_SC_RESPONSE_RECEIVED? DI_SC_RESPONSE_RECEIVED { get; set; }

    [InverseProperty("DI_SC")]
    public virtual ICollection<DI_SC_TRACKING> DI_SC_TRACKING { get; set; } = new List<DI_SC_TRACKING>();

    [ForeignKey("SC_ACCEPT_SD_ID")]
    [InverseProperty("DI_SC")]
    public virtual SC_ACCEPT_SD_L? SC_ACCEPT_SD { get; set; }

    [ForeignKey("SC_TYPE_ID")]
    [InverseProperty("DI_SC")]
    public virtual DI_SC_TYPE_L? SC_TYPE { get; set; }
}

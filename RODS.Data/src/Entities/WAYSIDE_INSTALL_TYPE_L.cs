using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class WAYSIDE_INSTALL_TYPE_L
{
    [Key]
    public int WAYSIDE_INSTALL_TYPE_ID { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("WAYSIDE_INSTALL_TYPE")]
    public virtual ICollection<WAYSIDE_EQUIPMENT> WAYSIDE_EQUIPMENT { get; set; } = new List<WAYSIDE_EQUIPMENT>();
}

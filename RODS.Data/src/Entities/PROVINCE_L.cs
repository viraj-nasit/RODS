using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class PROVINCE_L
{
    [Key]
    public int PROVINCE_ID { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string PROVINCE_ABBREV_ENG { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? PROVINCE_ABBREV_FRE { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("PROVINCE")]
    public virtual ICollection<CITY_TOWN_L> CITY_TOWN_L { get; set; } = new List<CITY_TOWN_L>();

    [InverseProperty("PROVINCE")]
    public virtual ICollection<OCCURRENCE> OCCURRENCE { get; set; } = new List<OCCURRENCE>();

    [InverseProperty("PROVINCE")]
    public virtual ICollection<STATION_L> STATION_L { get; set; } = new List<STATION_L>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class CITY_TOWN_L
{
    [Key]
    public int CITY_TOWN_ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? EMR_NO { get; set; }

    public int PROVINCE_ID { get; set; }

    [StringLength(65)]
    [Unicode(false)]
    public string? CITY_TOWN_NAME { get; set; }

    public int? LONGITUDE { get; set; }

    public int? LATITUDE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("CITY_TOWN")]
    public virtual ICollection<OCCURRENCE> OCCURRENCE { get; set; } = new List<OCCURRENCE>();

    [ForeignKey("PROVINCE_ID")]
    [InverseProperty("CITY_TOWN_L")]
    public virtual PROVINCE_L PROVINCE { get; set; } = null!;
}

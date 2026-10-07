using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class STATION_L
{
    [Key]
    public int STATION_ID { get; set; }

    public int? PROVINCE_ID { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string DESC_ENG { get; set; } = null!;

    [StringLength(35)]
    [Unicode(false)]
    public string? DESC_FRE { get; set; }

    public int STATUS { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [InverseProperty("BRAKE_STATION_LAST_TEST")]
    public virtual ICollection<EQUIPMENT> EQUIPMENTBRAKE_STATION_LAST_TEST { get; set; } = new List<EQUIPMENT>();

    [InverseProperty("CAR_ORIGIN")]
    public virtual ICollection<EQUIPMENT> EQUIPMENTCAR_ORIGIN { get; set; } = new List<EQUIPMENT>();

    [InverseProperty("PLACE")]
    public virtual ICollection<OCCURRENCE> OCCURRENCE { get; set; } = new List<OCCURRENCE>();

    [ForeignKey("PROVINCE_ID")]
    [InverseProperty("STATION_L")]
    public virtual PROVINCE_L? PROVINCE { get; set; }

    [InverseProperty("TRAIN_DESTINATION")]
    public virtual ICollection<TRAIN> TRAINTRAIN_DESTINATION { get; set; } = new List<TRAIN>();

    [InverseProperty("TRAIN_ORIGIN")]
    public virtual ICollection<TRAIN> TRAINTRAIN_ORIGIN { get; set; } = new List<TRAIN>();

    [InverseProperty("CREW_DESTINATION")]
    public virtual ICollection<TRAIN_OPERATION> TRAIN_OPERATIONCREW_DESTINATION { get; set; } = new List<TRAIN_OPERATION>();

    [InverseProperty("CREW_ORIGIN")]
    public virtual ICollection<TRAIN_OPERATION> TRAIN_OPERATIONCREW_ORIGIN { get; set; } = new List<TRAIN_OPERATION>();
}

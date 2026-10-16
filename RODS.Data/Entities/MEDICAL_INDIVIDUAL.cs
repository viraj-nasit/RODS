using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

[PrimaryKey("OCC_ID", "MEDICAL_INDIVIDUAL_SEQ")]
public partial class MEDICAL_INDIVIDUAL
{
    [Key]
    public int OCC_ID { get; set; }

    [Key]
    public int MEDICAL_INDIVIDUAL_SEQ { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    [StringLength(25)]
    [Unicode(false)]
    public string? LAST_NAME { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? FIRST_NAME { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DATE_OF_BIRTH { get; set; }

    public int? INJURY_DG_RELATED_IND { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? ADDR_STREET { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? ADDR_CITY { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PROVINCE { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? ADDR_COUNTRY { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? ADDR_POSTAL_CODE { get; set; }

    public int? LANGUAGE_ID { get; set; }

    [StringLength(13)]
    [Unicode(false)]
    public string? PHONE_NO { get; set; }

    public int? INDIVIDUAL_ROLE_ID { get; set; }

    public int? MEDICAL_CONDITION_ID { get; set; }

    public int? TOXICOLOGY_TEST_IND { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [ForeignKey("INDIVIDUAL_ROLE_ID")]
    [InverseProperty("MEDICAL_INDIVIDUAL")]
    public virtual INDIVIDUAL_ROLE_L? INDIVIDUAL_ROLE { get; set; }

    [ForeignKey("LANGUAGE_ID")]
    [InverseProperty("MEDICAL_INDIVIDUAL")]
    public virtual LANGUAGE_L? LANGUAGE { get; set; }

    [ForeignKey("MEDICAL_CONDITION_ID")]
    [InverseProperty("MEDICAL_INDIVIDUAL")]
    public virtual MEDICAL_CONDITION_L? MEDICAL_CONDITION { get; set; }

    [ForeignKey("OCC_ID")]
    [InverseProperty("MEDICAL_INDIVIDUAL")]
    public virtual OCCURRENCE OCC { get; set; } = null!;
}

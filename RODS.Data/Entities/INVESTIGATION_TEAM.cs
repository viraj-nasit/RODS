using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data;

public partial class INVESTIGATION_TEAM
{
    [Key]
    public int OCC_ID { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string OCC_NO { get; set; } = null!;

    public int? REPORTED_BY_ID { get; set; }

    public int? REPORTING_CO_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? REPORTED_DT { get; set; }

    public int? REPORTED_TIME { get; set; }

    public int? AGENCY_NOTIFIED_ID { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string? CLASS_1_NO_1 { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string? CLASS_1_NO_2 { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string? CLASS_1_NO_3 { get; set; }

    public int REGION_ID { get; set; }

    public int? DEPLOYED_IND { get; set; }

    public int? OTHER_REPORTS_RECEIVED_ID { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? IIC_NOTES { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? LAST_UPDATE_USER { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LAST_UPDATE_DT { get; set; }

    [StringLength(4000)]
    [Unicode(false)]
    public string? INVESTIGATOR_NOTES { get; set; }

    public int? REPORT_TAKEN_BY_CASS_IND_ID { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? REPORT_TAKEN_BY_CASS_WINDOWS_ID { get; set; }

    [ForeignKey("AGENCY_NOTIFIED_ID")]
    [InverseProperty("INVESTIGATION_TEAM")]
    public virtual AGENCY_NOTIFIED_L? AGENCY_NOTIFIED { get; set; }

    [InverseProperty("OCC")]
    public virtual ICollection<INVEST_TEAM_OTHER_RPT> INVEST_TEAM_OTHER_RPT { get; set; } = new List<INVEST_TEAM_OTHER_RPT>();

    [ForeignKey("OCC_ID")]
    [InverseProperty("INVESTIGATION_TEAM")]
    public virtual OCCURRENCE OCC { get; set; } = null!;

    [ForeignKey("OTHER_REPORTS_RECEIVED_ID")]
    [InverseProperty("INVESTIGATION_TEAM")]
    public virtual OTHER_REPORTS_RECEIVED_L? OTHER_REPORTS_RECEIVED { get; set; }

    [ForeignKey("REGION_ID")]
    [InverseProperty("INVESTIGATION_TEAM")]
    public virtual REGION_L REGION { get; set; } = null!;

    [ForeignKey("REPORTED_BY_ID")]
    [InverseProperty("INVESTIGATION_TEAM")]
    public virtual REPORTED_BY_L? REPORTED_BY { get; set; }

    [ForeignKey("REPORTING_CO_ID")]
    [InverseProperty("INVESTIGATION_TEAM")]
    public virtual REPORTING_CO_L? REPORTING_CO { get; set; }
}

namespace TSB.RODS.Data.Models;

public class InvestigationTeamVm
{
    public int OccId { get; set; }
    public string OccNo { get; set; } = null!;
    public int? ReportedById { get; set; }
    public int? ReportingCoId { get; set; }
    public DateTime? ReportedDt { get; set; }
    public int? ReportedTime { get; set; }
    public int? AgencyNotifiedId { get; set; }
    public string? Class1No1 { get; set; }
    public string? Class1No2 { get; set; }
    public string? Class1No3 { get; set; }
    public int RegionId { get; set; }
    public int? DeployedInd { get; set; }
    public int? OtherReportsReceivedId { get; set; }
    public string? IicNotes { get; set; }
    public string? LastUpdateUser { get; set; }
    public DateTime? LastUpdateDt { get; set; }
    public string? InvestigatorNotes { get; set; }
    public int? ReportTakenByCassIndId { get; set; }
    public string? ReportTakenByCassWindowsId { get; set; }
    public List<InvestTeamOtheRPTVm> InvestTeamOtherRpt { get; set; }

}

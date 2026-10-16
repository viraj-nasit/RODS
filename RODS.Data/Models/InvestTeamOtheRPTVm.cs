namespace TSB.RODS.Data.Models;

public class InvestTeamOtheRPTVm
{
    public int OccId { get; set; }
    public string OccNo { get; set; } = null!;
    public int OtherReportsReceivedId { get; set; }
    public string? LastUpdateUser { get; set; }
    public DateTime? LastUpdateDt { get; set; }
}

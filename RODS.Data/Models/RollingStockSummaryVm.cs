namespace TSB.RODS.Data.Models;

public sealed class RollingStockSummaryRowVm : RollingStockVm
{
    public string TypeDescEng { get; set; } = "";
    public string TypeDescFre { get; set; } = "";

    public RollingStockSummaryRowVm(ROLLING_STOCK row) : base(row)
    {
        TypeDescEng = row.RS_TYPE?.DESC_ENG ?? "";
        TypeDescFre = row.RS_TYPE?.DESC_FRE ?? "";
    }
}

public sealed class RollingStockSummaryVm
{
    public int OccId { get; set; }
    public string OccNo { get; set; } = "";
    public int? SelectedTrainSeq { get; set; }
    public List<TrainVm> Trains { get; set; } = [];
    public List<RollingStockSummaryRowVm> RollingStocks { get; set; } = [];
    public int TotalInvolved { get; set; }
    public int TotalDerailed { get; set; }
    public int TotalDgInvolved { get; set; }
    public int TotalDgReleased { get; set; }
    public bool HasInconsistentDgRelease { get; set; }
}

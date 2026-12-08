namespace TSB.RODS.Data.Models;

public class TrainScreenItemVm
{
    public TrainVm Train { get; set; } = new();
    public TrainOperationVm Operation { get; set; } = new();
    public bool HasRollingStock { get; set; }
    public List<TrainMandatoryRuleVm> MandatoryRules { get; set; } = [];
}

public class TrainMandatoryRuleVm
{
    public int ConditionId { get; set; }
    public string WebControlId { get; set; } = "";
    public string MessageEng { get; set; } = "";
    public string MessageFre { get; set; } = "";
}

public class TrainScreenVm
{
    public int OccId { get; set; }
    public string OccNo { get; set; } = null!;
    public bool CanWrite { get; set; }
    public int? SavedTrainSeq { get; set; }
    public List<TrainScreenItemVm> Trains { get; set; } = [];
    public List<TrainMandatoryRuleVm> CrewMandatoryRules { get; set; } = [];
}

namespace TSB.RODS.Data.Models;

public class TrainSignalsItemVm
{
    public TrainVm Train { get; set; } = new();
    public SignalVm Signal { get; set; } = new();
    public List<WaysideEquipmentVm> Waysides { get; set; } = [];
}

public class TrainSignalsScreenVm
{
    public int OccId { get; set; }
    public string OccNo { get; set; } = "";
    public bool CanWrite { get; set; }
    public int? SavedTrainSeq { get; set; }
    public bool RequiresDatabaseUpdate { get; set; }
    public List<TrainSignalsItemVm> Trains { get; set; } = [];
}

public class TrainSignalsSaveVm
{
    public SignalVm Signal { get; set; } = new();
    public WaysideEquipmentVm? Wayside { get; set; }
    public string? WaysideAction { get; set; }
}

public class SignalNumberStorageVm
{
    public int TrainSeq { get; set; }
    public string? Value { get; set; }
    public string? Source { get; set; }
}

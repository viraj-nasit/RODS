namespace TSB.RODS.Data.Models;

public sealed class EquipmentTrainVm
{
    public int TrainSeq { get; set; }
    public string TrainNoName { get; set; } = null!;
}

public sealed class EquipmentRollingStockVm
{
    public int RsInitialSeq { get; set; }
    public string RsInitialNo { get; set; } = null!;
}

public sealed class EquipmentScreenVm
{
    public int OccId { get; set; }
    public string OccNo { get; set; } = null!;
    public DateTime OccurrenceDate { get; set; }
    public bool CanWrite { get; set; }
    public int? SelectedTrainSeq { get; set; }
    public int? SelectedRsInitialSeq { get; set; }
    public List<EquipmentTrainVm> Trains { get; set; } = [];
    public List<EquipmentRollingStockVm> RollingStocks { get; set; } = [];
    public EquipmentVm? Equipment { get; set; }
}

public sealed class EquipmentScreenErrorVm
{
    public string Error { get; set; } = null!;
}

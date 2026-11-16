namespace TSB.RODS.Data.Models;

public sealed class OccurrenceSearchPageVm
{
    public List<OccurrenceSearchRowVm> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public bool IsLimited { get; set; }
}

public sealed class OccurrenceSearchRowVm : MyOccurrence
{
    public string OccClassEng { get; set; } = "";
    public string OccClassFre { get; set; } = "";
    public string ProvinceEng { get; set; } = "";
    public string ProvinceFre { get; set; } = "";
}

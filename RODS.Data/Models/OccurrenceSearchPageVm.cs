namespace TSB.RODS.Data.Models;

public sealed class OccurrenceSearchPageVm
{
    public List<MyOccurrence> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public bool IsLimited { get; set; }
}

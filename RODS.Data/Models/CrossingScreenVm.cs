namespace TSB.RODS.Data.Models;

public class CrossingScreenVm
{
    public CrossingVm Crossing { get; set; } = new();
    public bool CanWrite { get; set; }
    public List<string> RequiredFields { get; set; } = [];
    public int? OccurrenceSubdivisionId { get; set; }
    public string? OccurrenceSubdivisionName { get; set; }
    public string? OccurrenceSubdivisionNameFre { get; set; }
    public decimal? OccurrenceMileage { get; set; }
}

public class CrossingLookupPageVm
{
    public List<TcLocationVm> Items { get; set; } = [];
    public int TotalCount { get; set; }
}

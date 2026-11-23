namespace TSB.RODS.Data.Models;

public class TrackScreenVm
{
    public TrackVm Track { get; set; } = new();
    public List<TrackInspectVm> Inspections { get; set; } = [];
    public bool CanWrite { get; set; }
    public bool InspectionRequired { get; set; }
    public bool TrackRequired { get; set; }
    public int[] RequiredTrackTypes { get; set; } = [];
}

public class TrackInspectionSaveVm
{
    public TrackVm Track { get; set; } = new();
    public TrackInspectVm Inspection { get; set; } = new();
}

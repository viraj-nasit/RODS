namespace TSB.RODS.Data.Models;

public class GeometryScreenVm
{
    public TrackGeometryVm Geometry { get; set; } = new();
    public bool CanWrite { get; set; }
    public bool RequiresDatabaseUpdate { get; set; }
}

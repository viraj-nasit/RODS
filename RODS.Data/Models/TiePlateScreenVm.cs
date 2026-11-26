namespace TSB.RODS.Data.Models;

public class TiePlateScreenVm
{
    public TiePlateVm TiePlate { get; set; } = new();
    public DateTime OccDt { get; set; }
    public bool CanWrite { get; set; }
    public bool RequiresDatabaseUpdate { get; set; }
}

namespace TSB.RODS.Data.Models;

public class TiePlateScreenVm
{
    public TiePlateVm TiePlate { get; set; } = new();
    public bool CanWrite { get; set; }
    public bool RequiresDatabaseUpdate { get; set; }
}

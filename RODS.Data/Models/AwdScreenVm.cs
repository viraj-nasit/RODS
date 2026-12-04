namespace TSB.RODS.Data.Models;

public class AwdScreenVm
{
    public AwdVm Awd { get; set; } = new();
    public DateTime OccDt { get; set; }
    public bool CanWrite { get; set; }
    public bool AwdTypeRequired { get; set; }
}

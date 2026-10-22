namespace TSB.RODS.Data.Models
{
    public class AwdTypeVm
    {
        public int AwdTypeId { get; set; }

        public string DescEng { get; set; } = null!;

        public string? DescFre { get; set; }

        public string TcAwdType { get; set; } = null!;

        public int Status { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }
    }
}

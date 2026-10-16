namespace TSB.RODS.Data.Models
{
    public class StationVm
    {
        public int StationId { get; set; }
        public int? ProvinceId { get; set; }
        public string DescEng { get; set; } = null!;
        public string? DescFre { get; set; }
        public int Status { get; set; }
        public string? LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}
namespace TSB.RODS.Data.Models
{
    public class ProvinceVm
    {
        public int ProvinceId { get; set; }
        public string ProvinceAbbrevEng { get; set; } = null!;
        public string? ProvinceAbbrevFre { get; set; }
        public string DescEng { get; set; } = null!;
        public string? DescFre { get; set; }
        public int Status { get; set; }
        public string? LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}
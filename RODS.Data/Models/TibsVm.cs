namespace TSB.RODS.Data.Models
{
    public class TibsVm
    {
        public int TibsId { get; set; }
        public string DescEng { get; set; } = null!;
        public string? DescFre { get; set; }
        public int Status { get; set; }
        public string? LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}
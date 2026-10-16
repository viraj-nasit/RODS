namespace TSB.RODS.Data.Models
{
    public class CauseCodeVm
    {
        public int CauseCodeId { get; set; }
        public int? CauseCodeParentId { get; set; }
        public string DescEng { get; set; } = null!;
        public string? DescFre { get; set; }
        public string? FraCode { get; set; }
        public int Status { get; set; }
        public string? LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}
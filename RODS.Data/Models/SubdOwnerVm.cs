namespace TSB.RODS.Data.Models
{
    public class SubdOwnerVm
    {
        public int SubdOwnerId { get; set; }
        public string DescEng { get; set; } = null!;
        public string? DescFre { get; set; }
        public string SubdOwnerAbbrevEng { get; set; } = null!;
        public string? SubdOwnerAbbrevFre { get; set; }
        public int Status { get; set; }
        public string? LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}
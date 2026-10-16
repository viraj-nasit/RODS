namespace TSB.RODS.Data.Models
{
    public class SubdNameVm
    {
        public int SubdNameId { get; set; }
        public int SubdOwnerId { get; set; }
        public string DescEng { get; set; }
        public string DescFre { get; set; }
        public decimal SubdStartMile { get; set; }
        public decimal SubdEndMile { get; set; }
        public int Status { get; set; }
        public string LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}
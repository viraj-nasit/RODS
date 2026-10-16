namespace TSB.RODS.Data.Models
{
    public class XingSightlineVm
    {
        public int XingSightlineId { get; set; }
        public string DescEng { get; set; }
        public string DescFre { get; set; }
        public int Status { get; set; }
        public string LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}
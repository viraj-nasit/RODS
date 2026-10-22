namespace TSB.RODS.Data.Models
{
    public class RoadConditionVm
    {
        public int RoadConditionId { get; set; }
        public string DescEng { get; set; }
        public string DescFre { get; set; }
        public int Status { get; set; }
        public string LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}
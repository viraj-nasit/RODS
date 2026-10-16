namespace TSB.RODS.Data.Models
{
    public class ProductTypeVm
    {
        public int ProductTypeId { get; set; }
        public string DgClass { get; set; }
        public string DescEng { get; set; }
        public string DescFre { get; set; }
        public string UnnaNo { get; set; }
        public int Status { get; set; }
        public string LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}
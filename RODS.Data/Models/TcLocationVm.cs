namespace TSB.RODS.Data.Models
{
    public class TcLocationVm
    {
        public string TcXingNo { get; set; }
        public int? TcSubdNameId { get; set; }
        public string TcSubdName { get; set; }
        public decimal SubdMileage { get; set; }
        public string StreetName { get; set; }
        public string SpurName { get; set; }
        public decimal? SpurMileage { get; set; }
        public int? TcAwdTypeId { get; set; }
        public string TcAwdType { get; set; }
        public int? RoadSpeed { get; set; }
        public int? NoOfTrainsDaily { get; set; }
        public int? NoOfVehiclesDaily { get; set; }
        public int? NoOfSwitchMovementsDaily { get; set; }
        public string LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}

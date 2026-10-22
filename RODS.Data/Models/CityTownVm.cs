namespace TSB.RODS.Data.Models
{
    public class CityTownVm
    {
        public int CityTownId { get; set; }
        public string? EmrNo { get; set; }
        public int ProvinceId { get; set; }
        public string? CityTownName { get; set; }
        public int? Longitude { get; set; }
        public int? Latitude { get; set; }
        public int Status { get; set; }
        public string? LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}
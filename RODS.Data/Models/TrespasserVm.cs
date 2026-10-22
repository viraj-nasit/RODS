namespace TSB.RODS.Data.Models
{
    public class TrespasserVm
    {
        public int OccId { get; set; }

        public string OccNo { get; set; } = null!;

        public int? NoTracks { get; set; }

        public int? FenceInd { get; set; }

        public int? FenceConditionId { get; set; }

        public int? SignInd { get; set; }

        public int? SignConditionId { get; set; }

        public int? EntryPointId { get; set; }

        public int? VehicleInd { get; set; }

        public int? VehicleTypeId { get; set; }

        public decimal? NearestXingMiles { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }
    }
}

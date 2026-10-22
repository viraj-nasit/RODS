namespace TSB.RODS.Data.Models
{
    public class TotalInjuriesVm
    {
        public int OccId { get; set; }

        public string OccNo { get; set; } = null!;

        public int? TotalFatal { get; set; }

        public int? TotalSerious { get; set; }

        public int? TotalMinor { get; set; }

        public int? TotalEmployee { get; set; }

        public int? TotalPassenger { get; set; }

        public int? TotalOther { get; set; }

        public int? TotalMotorist { get; set; }

        public int? TotalMotorVehPass { get; set; }

        public int? TotalPedestrian { get; set; }

        public int? TotalTrespasser { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }

    }
}

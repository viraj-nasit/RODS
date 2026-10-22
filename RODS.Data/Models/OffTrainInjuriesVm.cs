namespace TSB.RODS.Data.Models
{
    public class OffTrainInjuriesVm
    {
        public int OccId { get; set; }

        public string OccNo { get; set; } = null!;

        public int? OffFatalEmployee { get; set; }

        public int? OffMinorEmployee { get; set; }

        public int? OffSeriousEmployee { get; set; }

        public int? OffFatalMotorist { get; set; }

        public int? OffMinorMotorist { get; set; }

        public int? OffSeriousMotorist { get; set; }

        public int? OffFatalMotorPass { get; set; }

        public int? OffMinorMotorPass { get; set; }

        public int? OffSeriousMotorPass { get; set; }

        public int? OffFatalPassenger { get; set; }

        public int? OffMinorPassenger { get; set; }

        public int? OffSeriousPassenger { get; set; }

        public int? OffFatalPedestrian { get; set; }

        public int? OffMinorPedestrian { get; set; }

        public int? OffSeriousPedestrian { get; set; }

        public int? OffFatalTrespasser { get; set; }

        public int? OffMinorTrespasser { get; set; }

        public int? OffSeriousTrespasser { get; set; }

        public int? OffFatalOther { get; set; }

        public int? OffMinorOther { get; set; }

        public int? OffSeriousOther { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }

    }
}

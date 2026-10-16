namespace TSB.RODS.Data.Models
{
    public class OnTrainInjuriesVm
    {
        public int OccId { get; set; }

        public int TrainSeq { get; set; }

        public string OccNo { get; set; } = null!;

        public int? OnFatalEmployee { get; set; }

        public int? OnMinorEmployee { get; set; }

        public int? OnSeriousEmployee { get; set; }

        public int? OnFatalPassenger { get; set; }

        public int? OnMinorPassenger { get; set; }

        public int? OnSeriousPassenger { get; set; }

        public int? OnFatalOther { get; set; }

        public int? OnMinorOther { get; set; }

        public int? OnSeriousOther { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }

    }
}

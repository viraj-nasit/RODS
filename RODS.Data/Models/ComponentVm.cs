namespace TSB.RODS.Data.Models
{
    public class ComponentVm
    {
        #region properties
        public int OccId { get; set; }

        public int ComponentSeq { get; set; }

        public int? TrainSeq { get; set; }

        public int? RsInitialSeq { get; set; }

        public string OccNo { get; set; } = null!;

        public string? RsInitialNo { get; set; }

        public int? SuspectedFailureInd { get; set; }

        public int? PartNameId { get; set; }

        public string? Manufacturer { get; set; }

        public string? PartModel { get; set; }

        public DateTime? ManufacturedDt { get; set; }

        public DateTime? LastOverhaulDt { get; set; }

        public int? TestedInd { get; set; }

        public int? LabNameId { get; set; }

        public DateTime? DateSent { get; set; }

        public string? ProjectNo { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }

        #endregion
    }
}

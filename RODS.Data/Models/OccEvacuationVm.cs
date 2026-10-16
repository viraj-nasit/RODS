namespace TSB.RODS.Data.Models
{
    public class OccEvacuationVm
    {
        public int OccId { get; set; }

        public string OccNo { get; set; } = null!;

        public int? NoEvacuated { get; set; }

        public int? EvacInitiatedById { get; set; }

        public int? InitialAgencyId { get; set; }

        public int? EvacRadiusFt { get; set; }

        public int? EvacInjuriesInd { get; set; }

        public int? NoEvacInjuries { get; set; }

        public int? CommandPostInd { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }

        public string? ActionDescription { get; set; }

    }
}
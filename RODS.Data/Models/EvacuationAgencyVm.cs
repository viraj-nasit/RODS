namespace TSB.RODS.Data.Models
{
    public class EvacuationAgencyVm
    {
        public int OccId { get; set; }

        public int AgencyInvolvedSeq { get; set; }

        public string OccNo { get; set; } = null!;

        public int AgencyInvolvedId { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }
    }
}

namespace TSB.RODS.Data.Models
{
    public class UpdateEvacuationVM
    {
        public OccEvacuationVm OccEvacuationVm { get; set; }
        public ICollection<EvacuationAgencyVm> EvacuationAgencyVmList { get; set; }

    }
}
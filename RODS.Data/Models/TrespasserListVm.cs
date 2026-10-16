namespace TSB.RODS.Data.Models
{
    public class TrespasserListVm
    {
        public int OccId { get; set; }

        public int TrespasserSeq { get; set; }

        public string OccNo { get; set; } = null!;

        public int? TrespasserAge { get; set; }

        public int? TrespasserGenderId { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }

    }
}

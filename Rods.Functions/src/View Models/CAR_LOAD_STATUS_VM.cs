namespace TSB.RODS.Functions.Models
{
    internal class CAR_LOAD_STATUS_VM
    {
        public int CAR_LOAD_STATUS_ID { get; set; }

        public string DESC_ENG { get; set; } = null!;

        public string? DESC_FRE { get; set; }

        public int STATUS { get; set; }
    }
}
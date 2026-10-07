namespace RODS.Functions
{
    internal class CAUSE_CODE_VM
    {
        public int CAUSE_CODE_ID { get; set; }

        public int? CAUSE_CODE_PARENT_ID { get; set; }

        public string DESC_ENG { get; set; } = null!;

        public string? DESC_FRE { get; set; }

        public string? FRA_CODE { get; set; }

        public int STATUS { get; set; }
    }
}
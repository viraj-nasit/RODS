namespace TSB.RODS.Data.Models
{
    public class SummaryUpdateVm
    {
        public string? Summary { get; set; }
        public string? RailwaySummary { get; set; }
        public string? IicNotes { get; set; }
        public bool Deployed { get; set; }
        public string? Class1Number { get; set; }
        public string? Class2Number { get; set; }
        public string? Class3Number { get; set; }
        public string? LastUpdateUser { get; set; }
    }
}

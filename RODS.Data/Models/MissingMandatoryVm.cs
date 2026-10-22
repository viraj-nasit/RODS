namespace TSB.RODS.Data.Models
{
    public class MissingMandatoryVm
    {
        public int ConditionID { get; set; }
        public required string Field { get; set; }
        public required string ScreenID { get; set; }
        public required string Screen { get; set; }
        public string Url { get; set; }
        public string Message { get; set; }
        public required string WebControlID { get; set; }
        public required string Train { get; set; }
        public string? RS { get; set; }
        public required string ValidValue { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public required string WebControlType { get; set; }
        public required string InvalidValue { get; set; }
        public string Crew { get; set; }
    }
}

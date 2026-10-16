using System.Text.Json.Serialization;

namespace TSB.RODS.Data.Models
{
    public class MissingMandatoryConditions
    {
        [JsonPropertyName("conditionid")]
        public required int ConditionId { get; set; }
        [JsonPropertyName("field")]
        public string Field { get; set; }
        [JsonPropertyName("screenID")]
        public string ScreenId { get; set; }
        [JsonPropertyName("screen")]
        public string Screen { get; set; }
        [JsonPropertyName("url")]
        public string Url { get; set; }
        [JsonPropertyName("message")]
        public string Message { get; set; }
        [JsonPropertyName("webcontrol")]
        public string WebControl { get; set; }
        [JsonPropertyName("conditionalmandatory")]
        public bool ConditionalMandatory { get; set; }
        [JsonPropertyName("validValue")]
        public string ValidValue { get; set; }
        [JsonPropertyName("invalidValue")]
        public string InvalidValue { get; set; }
        [JsonPropertyName("minValue")]
        public decimal? MinValue { get; set; }
        [JsonPropertyName("maxValue")]
        public decimal? MaxValue { get; set; }
        [JsonPropertyName("webcontroltype")]
        public string WebControlType { get; set; }
        [JsonPropertyName("webpage")]
        public string WebPage { get; set; }
        [JsonPropertyName("iterate")]
        public bool Iterate { get; set; } = false;
        [JsonPropertyName("appliesto")]
        public string AppliesTo { get; set; }
        [JsonPropertyName("message_fre")]
        public string MessageFre { get; set; }
    }
}

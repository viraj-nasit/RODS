namespace TSB.RODS.Data.Models
{
    public class PropertyDamageListVm
    {
        public int OccId { get; set; }
        public string OccNo { get; set; } = "";
        public int PropertyDamageSeq { get; set; }
        public int? PropertyTypeId { get; set; }
        public int? DamageLevelId { get; set; }
        public int? DamageQty { get; set; }
        public string? PropertyTypeEng { get; set; }
        public string? PropertyTypeFre { get; set; }
        public string? DamageLevelEng { get; set; }
        public string? DamageLevelFre { get; set; }
    }
}

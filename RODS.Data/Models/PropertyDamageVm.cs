namespace TSB.RODS.Data.Models
{
    public class PropertyDamageVm
    {
        public int OccId { get; set; }
        public int PropertyDamageSeq { get; set; }
        public string OccNo { get; set; }
        public int? PropertyTypeId { get; set; }
        public int? DamageLevelId { get; set; }
        public int? DamageQty { get; set; }
        public string LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}

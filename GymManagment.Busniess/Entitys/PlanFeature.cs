namespace GymManagment.Busniess.Entitys
{
    public class PlanFeature : BaseEntity
    {
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;
        public string Key { get; set; } = null!;
        public string Label { get; set; } = null!;
        public string ValueType { get; set; } = "text";
        public string Value { get; set; } = null!;
    }
}


namespace GymManagment.Busniess.Entitys
{
    public class Plan : BaseEntity
    {
        #region Properties
        public string Name { get; set; }
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<PlanFeature> Features { get; set; } = new List<PlanFeature>();

        #endregion
    }
}

namespace GymManagment.Busniess.Entitys
{
    public class Feature : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Icon { get; set; } = "bi-stars";
        public ICollection<BranchFeature> BranchFeatures { get; set; } = new List<BranchFeature>();
    }
}

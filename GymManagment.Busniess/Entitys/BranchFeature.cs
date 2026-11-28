namespace GymManagment.Busniess.Entitys
{
    public class BranchFeature
    {
        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;
        public int FeatureId { get; set; }
        public Feature Feature { get; set; } = null!;
    }
}

namespace GymManagment.Busniess.Entitys
{
    public class Branch : BaseEntity
    {
        public string Name { get; set; } = null!;

        public string Code { get; set; } = null!;

        public string Address { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string WorkingHours { get; set; } = string.Empty;

        public string? MapUrl { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<BranchFeature> BranchFeatures { get; set; } = new List<BranchFeature>();
    }
}
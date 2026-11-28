namespace GymManagment.Busniess.ViewModel.HomeViewModel
{
    public class HomePageViewModel
    {
        public int MemberCount { get; set; }
        public int TrainerCount { get; set; }
        public int ActiveMemberships { get; set; }
        public int BranchCount { get; set; }
        public List<BranchCardViewModel> Branches { get; set; } = new();
        public List<PlanCardViewModel> Plans { get; set; } = new();
    }

    public class BranchCardViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string WorkingHours { get; set; } = string.Empty;
        public string? MapUrl { get; set; }
        public string ImageUrl { get; set; } = "/images/branch-nasr.jpg";
        public List<FeatureBadgeViewModel> Features { get; set; } = new();
    }

    public class FeatureBadgeViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = "bi-stars";
    }

    public class PlanCardViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }
        public List<string> Features { get; set; } = new();
    }
}

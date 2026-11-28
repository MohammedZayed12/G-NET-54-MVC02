using GymManagment.Busniess.Enum;
namespace GymManagment.Busniess.ViewModel.member
{
    public class MemberIndexViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Photo { get; set; }
        public DateTime? JoinDate { get; set; }
        public DateTime? EndnDate { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string address { get; set; }
        public string? PlanName { get; set; }
    }
}

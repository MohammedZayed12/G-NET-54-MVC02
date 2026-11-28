using GymManagment.Busniess.Enum;
 

namespace GymManagment.Busniess.Entitys
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public Gender gender { get; set; }
        public Address Address { get; set; } = null!;

        public int? BranchId { get; set; }
        public Branch? Branch { get; set; }
    }
}

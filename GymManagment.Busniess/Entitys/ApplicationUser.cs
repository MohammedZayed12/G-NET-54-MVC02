using Microsoft.AspNetCore.Identity;
 
namespace GymManagment.Busniess.Entitys
{
    public class ApplicationUser:IdentityUser
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public int? BranchId { get; set; }
        public Branch? Branch { get; set; }
    }
}

using GymManagment.Busniess.Enum;
namespace GymManagment.Busniess.Entitys
{
    public class Trainer : User
    {
        public Speciality speciality { get; set; }
        public DateTime hiredate { get; set; }

        public ICollection<Session> sessions { get; set; } = [];

         public string? TrainerApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }

     }
}

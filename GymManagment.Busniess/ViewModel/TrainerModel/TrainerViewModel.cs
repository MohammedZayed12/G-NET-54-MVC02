using GymManagment.Busniess.Enum;
namespace GymManagment.Busniess.ViewModel.TrainerModel
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string ?Name { get; set; }

        public Speciality Speciality { get; set; }

        public string? Email { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string? City { get; set; }
        public int Phone { get; set; }
        public string? Street { get; set; }
        public int? BindingNumber { get; set; }
    }
}

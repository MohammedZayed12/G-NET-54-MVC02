using System.ComponentModel.DataAnnotations;

namespace GymManagment.Busniess.ViewModel.PlanView
{
    public class CreatePlanViewModel
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Range(1, 3650)]
        public int DurationDays { get; set; }

        [Range(typeof(decimal), "0.01", "1000000")]
        public decimal Price { get; set; }
    }
}
 
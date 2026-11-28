using GymManagment.Busniess.Enum;
using System.ComponentModel.DataAnnotations;

namespace GymManagment.Busniess.ViewModel.TrainerModel
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Name must be between 3 and 100 characters.")]
        [Display(Name = "Trainer Name")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Gender is required.")]
        [EnumDataType(typeof(Gender),
            ErrorMessage = "Please select a valid gender.")]
        [Display(Name = "Gender")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Speciality is required.")]
        [EnumDataType(typeof(Speciality),
            ErrorMessage = "Please select a valid speciality.")]
        [Display(Name = "Speciality")]
        public Speciality Speciality { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(150,
            ErrorMessage = "Email cannot exceed 150 characters.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "City is required.")]
        [StringLength(100,
            ErrorMessage = "City cannot exceed 100 characters.")]
        [Display(Name = "City")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "Street is required.")]
        [StringLength(200,
            ErrorMessage = "Street cannot exceed 200 characters.")]
        [Display(Name = "Street")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = "Building number is required.")]
        [Range(1, 10000,
            ErrorMessage = "Building number must be between 1 and 10000.")]
        [Display(Name = "Building Number")]
        public int BindingNumber { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Password must be at least 8 characters.")]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm password is required.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),
            ErrorMessage = "Password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
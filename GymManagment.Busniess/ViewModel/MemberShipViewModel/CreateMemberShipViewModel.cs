using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
namespace GymManagment.Busniess.ViewModel.MemberShipViewModel
{
    public class CreateMemberShipViewModel
    {
        [Required(ErrorMessage = "Please select a member")]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Please select a plan")]
        public int PlanId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; } = DateTime.Now.AddMonths(1);

    
    }
}

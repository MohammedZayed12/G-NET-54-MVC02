namespace GymManagment.Busniess.ViewModel.MemberShipViewModel
{
    public class MemberShipView
    {
        public int Id { get; set; }

        public string MemberName { get; set; } = null!;

        public string PlanName { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
        public int remainingDays
        {
            get
            {
                return (EndDate - DateTime.Now).Days;
            }
        }
    }

}
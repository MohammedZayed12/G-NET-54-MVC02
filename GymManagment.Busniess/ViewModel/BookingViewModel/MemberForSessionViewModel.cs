 
namespace GymManagment.Busniess.ViewModel.BookingViewModel
{
    public class MemberForSessionViewModel
    {
        public int sessionid {get;set;}
        public int memberid{get;set;}
        public string membername { get; set; } = string.Empty;
        public string BookingDataTime { get; set; } = string.Empty;

        public bool Isattended {get;set;}
    }
}

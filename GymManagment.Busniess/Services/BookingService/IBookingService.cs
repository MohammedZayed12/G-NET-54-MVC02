using GymManagment.Busniess.ResultPattern;
using GymManagment.Busniess.ViewModel.BookingViewModel;
using GymManagment.Busniess.ViewModel.MemberShipViewModel;
 using GymManagment.Busniess.ViewModel.SessionViewModel;

namespace GymManagment.Busniess.Services.BookingService
{
    public interface IBookingService
    {
         Task<IEnumerable<SessionViewModel>> GetAllSession(CancellationToken ct);
         Task<IEnumerable<MemberForSessionViewModel>> GetMemberForSessionUpComingById(int SessionId,CancellationToken ct);
         Task<IEnumerable<MemberForSessionViewModel>> GetMemberForSessionOnGoingById(int SessionId, CancellationToken ct);
         Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownList(int sessionid, CancellationToken ct);
         Task<ResultPattern<bool>>CreateBooking(CreateBookingViewModel Booking, CancellationToken ct);
         Task<ResultPattern<bool>>CanselBooking(int memberid, int sessionid, CancellationToken ct);
         Task<ResultPattern<bool>> Isattend(int memberid, int sessionid, CancellationToken ct);
    }
}

using AutoMapper;
using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using GymManagment.Busniess.ResultPattern;
using GymManagment.Busniess.ViewModel.BookingViewModel;
using GymManagment.Busniess.ViewModel.MemberShipViewModel;
using GymManagment.Busniess.ViewModel.SessionViewModel;

namespace GymManagment.Busniess.Services.BookingService
{
    public class BookingService : IBookingService
    {
        private readonly IunitOfWork _IUNOF;
        public readonly IMapper _mapper;
        public BookingService(IunitOfWork iUNOF,IMapper mapper)
        {
            _IUNOF = iUNOF;
            _mapper = mapper;
        }

        public Task<ResultPattern<bool>> CanselBooking(int memberid, int sessionid, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<ResultPattern<bool>> CreateBooking(CreateBookingViewModel bookingModel,CancellationToken ct)
        {
            // 1. Validate the provided IDs.
            if (bookingModel.Sessionid <= 0 || bookingModel.memberid <= 0)
            {
                return ResultPattern<bool>.Validation(
                    "Invalid member ID or session ID.");
            }

            // 2. Find the member.
            var member = await _IUNOF
                .GetRepositorys<Member>()
                .GetById(bookingModel.memberid, ct);

            if (member is null)
            {
                return ResultPattern<bool>.NotFound(
                    "Member not found.");
            }

            // 3. Find the session.
            var session = await _IUNOF
                .GetRepositorys<Session>()
                .GetById(bookingModel.Sessionid, ct);

            if (session is null)
            {
                return ResultPattern<bool>.NotFound(
                    "Session not found.");
            }

            // 4. Only allow booking future sessions.
            if (session.StartDate <= DateTime.Now)
            {
                return ResultPattern<bool>.Validation(
                    "You can only book a session that has not started yet.");
            }

            // 5. Check whether the member has already booked this session.
            var bookingRepository = _IUNOF.GetRepositorys<Booking>();

            var alreadyBooked = await bookingRepository.Exsits(
                b => b.MemberId == bookingModel.memberid &&
                     b.SessionId == bookingModel.Sessionid,
                ct);

            if (alreadyBooked)
            {
                return ResultPattern<bool>.Fail(
                    "This member has already booked this session.");
            }

            // 6. Check available capacity.
            var bookedCount = await _IUNOF.Isession.GetCountOfBooked(
                bookingModel.Sessionid,
                ct);

            if (bookedCount >= session.Capacity)
            {
                return ResultPattern<bool>.Validation(
                    "This session is fully booked.");
            }

            // 7. Create the booking.
            var booking = new Booking
            {
                MemberId = bookingModel.memberid,
                SessionId = bookingModel.Sessionid,
                Date = session.StartDate,
                IsAttended = false
            };

            // 8. Add the booking to the repository.
            var added = await bookingRepository.AddAsync(booking);

            if (!added)
            {
                return ResultPattern<bool>.Fail(
                    "Failed to create the booking.");
            }

            // 9. Save changes.
            await bookingRepository.Savechanges(ct);

            return ResultPattern<bool>.Ok(true);
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSession(CancellationToken ct)
        {
            var bookings = await _IUNOF.Isession.GetAllSessionWithTrainerAndCategory(ct);
            var UpcommingSession = bookings.Where(b => b.EndDate > DateTime.Now);
            if (!UpcommingSession.Any()) return null;
            var map = _mapper.Map<IEnumerable<SessionViewModel>>(UpcommingSession);
            foreach(var session in map)
            {
                session.AvailableSlots =  session.Capacity - await _IUNOF.Isession.GetCountOfBooked(session.Id,ct);
            }
            return map;
        }

        public Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownList(int sessionid, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<MemberForSessionViewModel>> GetMemberForSessionUpComingById(int SessionId, CancellationToken ct)
        {
            var booking = await _IUNOF.bookingRepository.GetSessionsbyidAsync(SessionId, ct);
            return booking.Select(b => new MemberForSessionViewModel
            {
                memberid=b.Id,
                sessionid=b.SessionId,
                membername=b.Member.Name,
                BookingDataTime=b.CreatedAt.ToString("yyyy-mm-dd-hh:mm")
            }).ToList();
        }
        public async Task<IEnumerable<MemberForSessionViewModel>> GetMemberForSessionOnGoingById(int SessionId, CancellationToken ct)
        {
            var booking = await _IUNOF.bookingRepository.GetSessionsbyidAsync(SessionId, ct);
            return booking.Select(b => new MemberForSessionViewModel
            {
                memberid = b.Id,
                sessionid = b.SessionId,
                membername = b.Member.Name,
                BookingDataTime = b.CreatedAt.ToString("yyyy-mm-dd-hh:mm"),
                Isattended=b.IsAttended
                
            }).ToList();
        }

        public Task<ResultPattern<bool>> Isattend(int memberid, int sessionid, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}

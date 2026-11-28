using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using Microsoft.EntityFrameworkCore;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;
namespace GymManagment.DataAccess.Repository.Class
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        private readonly GymDbContext _db;

        public BookingRepository(GymDbContext db):base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Booking>> GetSessionsbyidAsync(int sessionid, CancellationToken ct)
        {
            var booking = _db.Bookings
                .AsNoTracking()
                .Include(p => p.Member)
                .Where(p => sessionid == p.SessionId);
            return booking;
        }
    }
}

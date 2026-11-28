using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using Microsoft.EntityFrameworkCore;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;

namespace GymManagment.DataAccess.Repository.Class
{
    public class SessionRepository : Repository<Session>, IsessionRepository
    {
        public readonly GymDbContext _db;

        public SessionRepository(GymDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Session>> GetAllSessionWithTrainerAndCategory(CancellationToken ct)
        {
            var Query = _db.sessions
                .AsNoTracking()
                .Include(t => t.Trainer)
                .Include(c => c.Category);

            return await Query.ToListAsync(ct);
        }

        public async Task<int> GetCountOfBooked(int Sessionid, CancellationToken ct = default)
        {
            return await _db.Bookings.AsNoTracking()
                .CountAsync(b => b.SessionId == Sessionid, ct);
        }

        public async Task<Session?> GetSessionByIdWithTrainerAndCategory(
            int Sessionid,
            CancellationToken ct)
        {
            return await _db.sessions.AsNoTracking()
                .Include(t => t.Trainer)
                .Include(c => c.Category)
                .FirstOrDefaultAsync(s => s.Id == Sessionid);
        }
    }
}
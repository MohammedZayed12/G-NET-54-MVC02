using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;
namespace GymManagment.DataAccess.Repository.Class
{
    public class MemberShipRepo : Repository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDbContext _db;

        public MemberShipRepo(GymDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<MemberShip>> GetAllActiveMembershipsAsync(Expression<Func<MemberShip, bool>>? expression, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _db.memberShips
                 .AsNoTracking()
                 .Include(m => m.Plan)
                 .Include(m => m.Member)
                 .Where(m => m.Plan.IsActive && m.EndDate > DateTime.Now);

            if (expression != null)
            {
                query = query.Where(expression);
            }

            return await query.ToListAsync(ct);
        }
    }
}
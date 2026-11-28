using GymManagment.Busniess.Entitys;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;
namespace GymManagment.DataAccess.Repository.Class
{
    public class MemberRepo : Repository<Member>
    {
        public MemberRepo(GymDbContext db) : base(db)
        {
        }

        public Task<Member?> GetWithDetails(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
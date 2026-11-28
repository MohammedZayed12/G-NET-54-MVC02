using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using Microsoft.EntityFrameworkCore;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;

namespace GymManagment.DataAccess.Repository.Class
{
    public class PlanRepository : IplanRepository
    {
        public readonly GymDbContext db;

        public PlanRepository(GymDbContext context)
        {
            db = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct)
        {
            return await db.Plans.ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct)
        {
            return await db.Plans.FindAsync(id, ct);
        }

        public void AddPlan(Plan plan)
        {
            db.Plans.Add(plan);
        }

        public async Task<int> UpdatePlanAsync(Plan plan, CancellationToken ct)
        {
            db.Plans.Update(plan);
            return await savechangesAsync(ct);
        }

        public void DeletePlan(int id)
        {
            var plan = db.Plans.Find(id);
            if (plan != null)
            {
                db.Plans.Remove(plan);
            }
        }

        public async Task<int> savechangesAsync(CancellationToken ct)
        {
            return await db.SaveChangesAsync(ct);
        }

        public async Task<bool> HasMembershipsAsync(int planId, CancellationToken ct)
        {
            return await db.memberShips
                .AnyAsync(m => m.PlanId == planId, ct);
        }
 
    }
}
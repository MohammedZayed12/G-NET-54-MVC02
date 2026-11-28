using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using Microsoft.EntityFrameworkCore;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;


namespace GymManagment.DataAccess.Repository.Class
{
    public class TrainerRepository : Repository<Trainer>, ITrainerRepository
    {
        public readonly GymDbContext _db;

        public TrainerRepository(GymDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<Trainer>> GetAllTrainersWithSpecializationAsync(CancellationToken ct = default)
        {
            return await _db.Set<Trainer>()
                 .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Trainer?> GetTrainerWithSpecializationByIdAsync(int id, CancellationToken ct = default)
        {
            return await _db.Set<Trainer>()
                 .AsNoTracking()
                 .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}
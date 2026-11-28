using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;

namespace GymManagment.DataAccess.Repository.Class
{
    public class Repository<TEntity> : IRepository<TEntity>
        where TEntity : BaseEntity
    {
        private readonly GymDbContext _db;

        public readonly DbSet<TEntity> _dbset;

        public Repository(GymDbContext db)
        {
            _db = db;
            _dbset = _db.Set<TEntity>();
        }

        public async Task<bool> AddAsync(TEntity entities)
        {
            await _dbset.AddAsync(entities);
            return true;
        }

        public async Task<IEnumerable<TEntity>> AddRang(IEnumerable<TEntity> entities,CancellationToken ct = default)
        {
            await _dbset.AddRangeAsync(entities, ct);
            return entities;
        }

        public void Delete(TEntity entity)
        {
            _dbset.Remove(entity);
        }

        // Get all entities or filter them using criteria.
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? criteria,CancellationToken ct = default)
        {
            var query = _dbset.AsNoTracking();

            if (criteria is not null)
            {
                query = query.Where(criteria);
            }

            return await query.ToListAsync(ct);
        }

        // Get all entities without applying a filter.
        public Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return GetAllAsync(null, ct);
        }

        public async Task<TEntity?> GetById(int id,CancellationToken ct = default)
        {
            return await _dbset.FirstOrDefaultAsync(p => p.Id == id,ct);
        }

        public async Task Savechanges(CancellationToken ct = default)
        {
            await _db.SaveChangesAsync(ct);
        }

        public async Task<bool> Exsits(Expression<Func<TEntity, bool>> expression,CancellationToken ct = default)
        {
            return await _dbset.AnyAsync(expression, ct);
        }

        public async Task<bool> Updated(TEntity entity)
        {
            _dbset.Update(entity);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<TEntity> FristorDefault(Expression<Func<TEntity, bool>> predicat,CancellationToken ct)
        {
            return await _dbset.FirstOrDefaultAsync(predicat, ct);
        }

        public async Task<TEntity?> FirstOrDefaultWithIncludeAsync<TProperty>(Expression<Func<TEntity, bool>> predicate,Expression<Func<TEntity, TProperty>> include,
                CancellationToken ct = default)
        {
            return await _dbset.Include(include)
                .FirstOrDefaultAsync(predicate, ct);
        }
 
    }
}
 
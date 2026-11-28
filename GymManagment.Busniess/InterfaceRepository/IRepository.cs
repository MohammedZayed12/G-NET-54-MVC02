using GymManagment.Busniess.Entitys;
 
using System.Linq.Expressions;
 
namespace GymManagment.Busniess.InterfaceRepository
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {
        // Get all entities
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> FirstOrDefaultWithIncludeAsync<TProperty>(Expression<Func<TEntity, bool>> predicate,Expression<Func<TEntity, TProperty>> include,
            CancellationToken ct = default);
        // Get entities using a filter
        Task<IReadOnlyList<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? criteria,CancellationToken ct = default);
        Task<TEntity?> GetById(int id, CancellationToken ct = default);
        Task<TEntity> FristorDefault(Expression<Func<TEntity, bool>> predicat, CancellationToken ct);
        Task<IEnumerable<TEntity>> AddRang(IEnumerable<TEntity> entities, CancellationToken ct = default);
        Task<bool> AddAsync(TEntity entities);
        Task<bool> Updated(TEntity entity);
        void Delete(TEntity entity);


        Task<bool> Exsits(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default);

        Task Savechanges(CancellationToken ct = default);
    }
}

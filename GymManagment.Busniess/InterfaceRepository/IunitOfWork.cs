using GymManagment.Busniess.Entitys;
 

namespace GymManagment.Busniess.InterfaceRepository
{
    public interface IunitOfWork
    {
        IMemberShipRepository _memberShipRepository { get; }
        public IBookingRepository bookingRepository {get;}
        IsessionRepository Isession { get; }
        IRepository<TEntity> GetRepositorys<TEntity>() where TEntity : BaseEntity, new();
        public Task<int> savechangesasync(CancellationToken ct);
    }
}

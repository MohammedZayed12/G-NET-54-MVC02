using GymManagment.Busniess.Entitys;
namespace GymManagment.Busniess.InterfaceRepository
{
    public interface IunitOfWorkIMeMberRepository
       : IRepository<Member>
    {
        Task<Member?> GetWithDetails(int id, CancellationToken ct = default);
    }
}

using GymManagment.Busniess.Entitys;
namespace GymManagment.Busniess.InterfaceRepository
{
    public interface IsessionRepository : IRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionWithTrainerAndCategory(CancellationToken ct);
        Task<Session> GetSessionByIdWithTrainerAndCategory(int Sessionid, CancellationToken ct);
        Task<int> GetCountOfBooked(int Sessionid,CancellationToken ct = default);

    }
}

using GymManagment.Busniess.Entitys;
 

namespace GymManagment.Busniess.InterfaceRepository
{
    public interface ITrainerRepository : IRepository<Trainer>
    {
        Task<IReadOnlyList<Trainer>> GetAllTrainersWithSpecializationAsync(CancellationToken ct = default);
        Task<Trainer?> GetTrainerWithSpecializationByIdAsync(int id, CancellationToken ct = default);
    }
}

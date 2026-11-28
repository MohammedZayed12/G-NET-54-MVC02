using GymManagment.Busniess.ViewModel.CategoryViewModel;
using GymManagment.Busniess.ViewModel.SessionViewModel;
using GymManagment.Busniess.ViewModel.TrainerModel;
using ResultPatternClass = GymManagment.Busniess.ResultPattern.ResultPattern;
using GymManagment.Busniess.ResultPattern;

namespace GymManagment.Busniess.Services.SessionServices
{
    public interface IsessionServices
    {
        Task<IEnumerable<SessionViewModel>> GetAllSession(CancellationToken ct = default);
        Task<ResultPatternClass> CreateSession(CreateSessionViewModel createSession, CancellationToken ct = default);

        Task<IEnumerable<TrainerViewModel>> GetTrainers(CancellationToken ct = default);
        Task<ResultPattern<SessionViewModel?>> GetSessionByid(int SessionId, CancellationToken ct);
        Task<ResultPatternClass> UpdateSession(int id, UpdateSessionViewModel CSVM, CancellationToken ct);
        Task<ResultPattern<UpdateSessionViewModel?>> GetSessionToUpdate(int id, CancellationToken ct);


        Task<IEnumerable<CategoryViewModel>> GetCategory(CancellationToken ct = default);

        Task<ResultPatternClass> RemoveSessionAsync(int id, CancellationToken ct);
    }
}

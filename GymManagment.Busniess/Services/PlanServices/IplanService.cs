using GymManagment.Busniess.ViewModel.PlanView;
using ResultPatternClass = GymManagment.Busniess.ResultPattern.ResultPattern;
namespace GymManagment.Busniess.Services.PlanServices
{
    public interface IplanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlan(CancellationToken ct=default);
        Task<PlanViewModel?> GetPlanById(int id, CancellationToken ct = default);
        Task<ResultPatternClass> UpdatedPlan(int id, UpdatedPlanView UPPV, CancellationToken ct = default);
        Task<bool> Activation(int id,CancellationToken ct = default);
        Task<UpdatedPlanView?> GetToUpdatedPlan(int id, CancellationToken ct);
        Task<ResultPatternClass> DeletePlan(int id, CancellationToken ct = default);
        Task<ResultPatternClass> CreatePlan(CreatePlanViewModel model, CancellationToken ct = default);
    }
}

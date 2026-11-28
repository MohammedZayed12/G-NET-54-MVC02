using GymManagment.Busniess.ViewModel.MemberShipViewModel;
 using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using ResultPatternClass = GymManagment.Busniess.ResultPattern.ResultPattern;
namespace GymManagment.Busniess.Services.MemberShipServices
{
    public interface ImemberShipService
    {
        Task<IEnumerable<MemberShipView>> GetActiveMembershipsAsync();
        Task<IEnumerable<PlanSelectListViewModel>> GetPlanSelectListAsync(CancellationToken ct);
        Task<IEnumerable<MemberSelectListViewModel>> GetMemberSelectListAsync(CancellationToken ct);
        Task<ResultPatternClass> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct);
        Task<ResultPatternClass> DeleteMemberShipAsync(int id, CancellationToken ct);
    }
}
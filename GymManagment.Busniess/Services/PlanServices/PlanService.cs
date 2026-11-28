using AutoMapper;
using GymManagment.Busniess.Entitys;
using ResultPatternClass = GymManagment.Busniess.ResultPattern.ResultPattern;
using GymManagment.Busniess.InterfaceRepository;
 using GymManagment.Busniess.ViewModel.PlanView;

namespace GymManagment.Busniess.Services.PlanServices
{
    public class PlanService : IplanService
    { 
        public IplanRepository _PlanRepository;
        public IRepository<MemberShip> _mempership;
        public readonly IMapper mapper;

        public PlanService(IMapper mapper, IplanRepository PlanRepository, IRepository<MemberShip> mempership)
        {
            this.mapper = mapper;
            _PlanRepository = PlanRepository;
            _mempership = mempership;

        }

        public async Task<UpdatedPlanView?> GetToUpdatedPlan(int id, CancellationToken ct)
        {
            var result = await _PlanRepository.GetPlanByIdAsync(id, ct);
            if (result == null ||await HasActiveMemberShip(id,ct)) return null;
             return  mapper.Map<UpdatedPlanView>(result);
             
        }

        public async Task<ResultPatternClass> UpdatedPlan(int id,UpdatedPlanView model,CancellationToken ct = default)
        {
            var plan = await _PlanRepository.GetPlanByIdAsync(id, ct);

            if (plan == null)
                return ResultPatternClass.NotFound("The Plan Is Not Found");

            if (await HasActiveMemberShip(id, ct))
                return ResultPatternClass.Fail("Cannot update plan with active membership");

            mapper.Map(model, plan);

            plan.UpdatedAt = DateTime.UtcNow;

            var updated = await _PlanRepository.UpdatePlanAsync(plan, ct);

            if (updated <= 0)
                return ResultPatternClass.Fail("Failed To Update");

            return ResultPatternClass.OK();
        }

        public async Task<bool> Activation(int id, CancellationToken ct = default)
        {
            var Plan = await _PlanRepository.GetPlanByIdAsync(id, ct);
            if (Plan == null || await HasActiveMemberShip(id, ct)) return false;
            Plan.IsActive = Plan.IsActive == true ? false : true;
            Plan.UpdatedAt = DateTime.UtcNow;
            var res= await _PlanRepository.UpdatePlanAsync(Plan, ct);
            return res > 0;
        }


        public async Task<IEnumerable<PlanViewModel>> GetAllPlan(CancellationToken ct)
        {
            var plans = await _PlanRepository.GetAllPlansAsync(ct);
            if (plans == null || !plans.Any())
            {
                return Enumerable.Empty<PlanViewModel>();
            }
            var Vplan = mapper.Map<IEnumerable<PlanViewModel>>(plans);
            return Vplan;
        }

        public async Task<ResultPatternClass> DeletePlan(int id,CancellationToken ct = default)
        {
            var plan = await _PlanRepository.GetPlanByIdAsync(id, ct);

            if (plan == null)
            {
                return ResultPatternClass.NotFound("The Plan Is Not Found");
            }

            var hasMemberships = await _PlanRepository.HasMembershipsAsync(id, ct);

            if (hasMemberships)
            {
                return ResultPatternClass.Fail(
                    "Cannot delete this plan because memberships are associated with it.");
            }

            _PlanRepository.DeletePlan(id);

            var deleted = await _PlanRepository.savechangesAsync(ct);

            if (deleted <= 0)
            {
                return ResultPatternClass.Fail("Failed To Delete");
            }

            return ResultPatternClass.OK();
        }
 
        public async Task<PlanViewModel?> GetPlanById(int id, CancellationToken ct)
        {
            var plan = await _PlanRepository.GetPlanByIdAsync(id, ct);

            if (plan == null)
            {
                return null;
            }

            return mapper.Map<PlanViewModel>(plan);
        }
        public async Task<ResultPatternClass> CreatePlan(CreatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = mapper.Map<Plan>(model);
            plan.IsActive = true; plan.CreatedAt = DateTime.UtcNow; _PlanRepository.AddPlan(plan);
            var result = await _PlanRepository.savechangesAsync(ct);
            if (result <= 0) 
            { 
                return ResultPatternClass.Fail("Failed To Create Plan");
            }
            return ResultPatternClass.OK();
        }

        #region HelperMeathod
        public async Task<bool> HasActiveMemberShip(int Planid, CancellationToken ct)
        {
            return await _mempership.Exsits(p => p.PlanId == Planid && p.EndDate >DateTime.UtcNow,ct);
        }




        #endregion
    }
}

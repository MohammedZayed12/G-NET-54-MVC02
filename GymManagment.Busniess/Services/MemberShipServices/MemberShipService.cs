using AutoMapper;
 using GymManagment.Busniess.ViewModel.MemberShipViewModel;
using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using ResultPatternClass = GymManagment.Busniess.ResultPattern.ResultPattern;

namespace GymManagment.Busniess.Services.MemberShipServices
{
    public class MemberShipService : ImemberShipService
    {
        public IunitOfWork _UOW { get; set; }

        public readonly IMapper _mapper;

        public MemberShipService(IunitOfWork UOW, IMapper mapper)
        {
            _UOW = UOW;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberShipView>> GetActiveMembershipsAsync()
        {
            var result = await _UOW._memberShipRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<MemberShipView>>(result);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlanSelectListAsync(CancellationToken ct)
        {
            var plans = await _UOW.GetRepositorys<Plan>().GetAllAsync(ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberSelectListAsync(CancellationToken ct)
        {
            var members = await _UOW.GetRepositorys<Member>().GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<ResultPatternClass> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct)
        {
            // الحل الجذري هنا: البحث المباشر في جدول الـ Members باستخدام الـ Generic Repository
            var memberExists = await _UOW.GetRepositorys<Member>().Exsits(m => m.Id == model.MemberId, ct);
            if (!memberExists)
            {
                return ResultPatternClass.NotFound("Member Not Found");
            }

            var planexists = await _UOW.GetRepositorys<Plan>().GetById(model.PlanId, ct);

            if (planexists is null)
            {
                return ResultPatternClass.NotFound("Plan Not Found");
            }

            if (!planexists.IsActive)
            {
                return ResultPatternClass.Validation("Plan is not Active");
            }

            var hasactivemembership = await _UOW._memberShipRepository.Exsits(m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now, ct);
            if (hasactivemembership)
            {
                return ResultPatternClass.Validation("Member already has an active membership");
            }

            var entity = new MemberShip
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = model.StartDate,
                EndDate = model.StartDate.AddDays(planexists.DurationDays)
            };

            await _UOW._memberShipRepository.AddAsync(entity);
            var result = await _UOW.savechangesasync(ct);

            if (result > 0)
            {
                return ResultPatternClass.OK();
            }
            else
            {
                return ResultPatternClass.Fail("Failed to create membership");
            }
        }

        public async Task<ResultPatternClass> DeleteMemberShipAsync(int id, CancellationToken ct)
        {
            var active = await _UOW._memberShipRepository.FristorDefault(m => m.Id == id&& m.EndDate > DateTime.Now, ct);
            if (active is null)
            {
                return ResultPatternClass.NotFound("Membership Not Found");
            }

             _UOW._memberShipRepository.Delete(active);
            var result=await _UOW.savechangesasync(ct);
            if (result > 0)
            {
                return ResultPatternClass.OK();
            }

            return ResultPatternClass.Fail("Failed to cancel membership");
        }
    }
}

using GymManagment.Busniess.ViewModel.HealthRecord;
using GymManagment.Busniess.ViewModel.member;
namespace GymManagment.Busniess.Services.MemberServices
{
    public interface IMemberServices
    {
        Task<IEnumerable<MemberIndexViewModel>> GetAll(CancellationToken ct, int? branchId = null);
        Task<bool> Create(CreateMemberViewModel cm, CancellationToken ct = default);
        Task<bool> IsEmailExistAsync(string email, CancellationToken ct = default);
        Task<bool> IsPhoneExistAsync(string phone, CancellationToken ct = default);
        Task<CreateHealthRecordViewModel?> GetHealthRecordV(int id,CancellationToken ct,int? branchId = null);
        Task<MemberIndexViewModel?> GetMemberDetailsById(int id, CancellationToken ct, int? branchId = null);
        Task<bool> UpdateModelbyid(int id, MemberToUpdateViewModel mtuv, CancellationToken ct=default);
        Task<bool> RemoveMemberAsync(int id, CancellationToken ct=default);
        Task<MemberToUpdateViewModel> GetmemberToUpdate(int id, CancellationToken ct=default);
        // Retrieves a member's details using the ApplicationUserId linked to their Identity account.
        Task<MemberIndexViewModel?> GetMemberDetailsByApplicationUserIdAsync(string applicationUserId,CancellationToken ct = default);
        Task<bool> IsMemberInTrainerSessionsAsync(int memberId,string applicationUserId,CancellationToken ct = default);
    }
}
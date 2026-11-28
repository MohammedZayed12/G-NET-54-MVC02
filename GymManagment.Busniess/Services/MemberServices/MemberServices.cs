using AutoMapper;
using GymManagment.Busniess.Attatchments;
using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using GymManagment.Busniess.ViewModel.HealthRecord;
using GymManagment.Busniess.ViewModel.member;
using Microsoft.AspNetCore.Identity;

namespace GymManagment.Busniess.Services.MemberServices
{
    public class MemberServices : IMemberServices
    {
        public IunitOfWork _UOW { get; set; }
        public readonly IMapper mapper;
        public readonly IAttatchmentServices _attatchmentServices;
        private readonly UserManager<ApplicationUser> _userManager;
        public MemberServices(IMapper mapper, IunitOfWork UOW, IAttatchmentServices attatchmentServices, UserManager<ApplicationUser> userManager)
        {
            this.mapper = mapper;
            _UOW = UOW;
            this._attatchmentServices = attatchmentServices;
            _userManager = userManager;
        }
        public async Task<bool> Create(CreateMemberViewModel cm, CancellationToken ct = default)
        {
            var memberrepo = _UOW.GetRepositorys<Member>();

            var email = cm.Email.Trim();

            // Find an existing Identity account by email.
            var applicationUser = await _userManager.FindByEmailAsync(email);

            // A public, unverified registration must never be linked to a staff-created member profile.
            if (applicationUser is not null && !applicationUser.EmailConfirmed)
            {
                return false;
            }

            if (applicationUser is null)
            {
                // Split the full name without changing the existing ViewModel.
                var nameParts = cm.Name.Trim()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                var firstName = nameParts[0];

                var lastName = nameParts.Length > 1? string.Join(' ', nameParts.Skip(1)): string.Empty;

                // Create an Identity account without assigning a default password.
                applicationUser = new ApplicationUser
                {
                    FirstName = firstName,
                    LastName = lastName,
                    UserName = email,
                    Email = email,
                    BranchId = cm.BranchId
                };

                var createUserResult = await _userManager.CreateAsync(applicationUser);

                if (!createUserResult.Succeeded)
                {
                    return false;
                }
            }

            // Ensure the Identity account has the Member role.
            if (!await _userManager.IsInRoleAsync(applicationUser, "Member"))
            {
                var roleResult = await _userManager.AddToRoleAsync(applicationUser,"Member");

                if (!roleResult.Succeeded)
                {
                    // Remove the newly created account if role assignment fails.
                    if (applicationUser.Id != string.Empty)
                    {
                        await _userManager.DeleteAsync(applicationUser);
                    }

                    return false;
                }
            }
 
            // check id the email is assosiated to another member
            var isMemberLinked = await memberrepo.Exsits(m => m.ApplicationUserId == applicationUser.Id,ct);
            //if assosiated return flase
            if (isMemberLinked)
            {
                return false;
            }

            // Map the CreateMemberViewModel to the Member entity.
            var member = mapper.Map<Member>(cm);

            // Link the member to the validated Identity account.
            member.ApplicationUserId = applicationUser.Id;
            // Upload Phota
            var storephoto=await _attatchmentServices.UploadAsync(cm.PhotoFile.OpenReadStream(), cm.PhotoFile.FileName, "MembersPhoto");
            if(!storephoto.Success)
            {
                return false;
            }
            await memberrepo.AddAsync(member);

            member.photo = storephoto.Value!;
            var res = await _UOW.savechangesasync(ct);
            if (res > 0)
            {
                return true;
            }
            return false;

        }

        public async Task<bool> IsEmailExistAsync(string email, CancellationToken ct = default)
        {
            return await _UOW.GetRepositorys<Member>().Exsits(m => m.Email == email);
        }

        public async Task<bool> IsPhoneExistAsync(string phone, CancellationToken ct = default)
        {
            return await _UOW.GetRepositorys<Member>().Exsits(p => p.Phone == phone);
        }

        public async Task<CreateHealthRecordViewModel?> GetHealthRecordV(int id,CancellationToken ct,int? branchId = null)
        {
            // Get the member whose health record is requested.
            var member = await _UOW
                .GetRepositorys<Member>()
                .GetById(id, ct);

            if (member is null)
                return null;

            // Ensure the member belongs to the requested branch.
            if (branchId.HasValue && member.BranchId != branchId.Value)
                return null;

            // Get the member's health record.
            var healthRecord = await _UOW
                .GetRepositorys<HealthRecord>()
                .FristorDefault(m => m.memberid == id, ct);

            if (healthRecord is null)
                return null;

            return mapper.Map<CreateHealthRecordViewModel>(healthRecord);
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct)
        {
            var member = await _UOW.GetRepositorys<Member>().GetById(id, ct);
            if (member == null)
            {
                return false;
            }

            var hasBooking = await _UOW.GetRepositorys<Booking>()
                .Exsits(b => b.MemberId == id && b.CreatedAt > DateTime.Now);
            if (hasBooking)
            {
                return false;
            }

            _UOW.GetRepositorys<Member>().Delete(member);
            var isdeleted = await _UOW.savechangesasync(ct);
            return isdeleted > 0;
        }

        public async Task<IEnumerable<MemberIndexViewModel>> GetAll(CancellationToken ct,int? branchId = null)
        {
            var memberrepo = _UOW.GetRepositorys<Member>();

            var members = await memberrepo.GetAllAsync(branchId.HasValue? m => m.BranchId == branchId.Value: null,
                ct);

            return mapper.Map<IEnumerable<MemberIndexViewModel>>(members);
        }

        public async Task<bool> UpdateModelbyid(int id, MemberToUpdateViewModel mtuv, CancellationToken ct)
        {
            var res = await _UOW.GetRepositorys<Member>().GetById(id,ct);
            if (res is null) return false;

            var EmailExist = await _UOW.GetRepositorys<Member>().Exsits(m => m.Email == mtuv.Email && m.Id != id,ct);
            var PhoneExist = await _UOW.GetRepositorys<Member>().Exsits(m => m.Phone == mtuv.Phone && m.Id != id,ct);
            if (EmailExist || PhoneExist) 
                return false;
            var oldPhoto = res.photo;
            //automapper
            mapper.Map(mtuv, res);
            if (mtuv.PhotoFile is not null)
            {
                ////mtuv.PhotoFile: دا بيجيب اسم الصوره
                //mtuv.PhotoFile.OpenReadStream(): دا بيجيب محتوي الصوره
                var storedphoto =await _attatchmentServices.UploadAsync(mtuv.PhotoFile.OpenReadStream(), mtuv.PhotoFile.FileName, "MembersPhoto");
                if(!storedphoto.Success)
                {
                    return false;
                }
                res.photo = storedphoto.Value!;
            }
            res.UpdatedAt = DateTime.Now;
            var result = await _UOW.GetRepositorys<Member>().Updated(res);
            if (result && mtuv.PhotoFile is not null && !string.IsNullOrWhiteSpace(oldPhoto))
            {
                await _attatchmentServices.DeleteAsync(
                    oldPhoto,
                    "MembersPhoto",
                    ct);
            }
            return result;
        }

        public async Task<MemberIndexViewModel?>GetMemberDetailsById(int id, CancellationToken ct, int? branchId = null)
          {
            // Retrieve the member by ID, restricting the search to the specified branch when provided.
            var details = await _UOW.GetRepositorys<Member>().GetAllAsync(
                  branchId.HasValue ? m => m.Id == id && m.BranchId == branchId.Value: m => m.Id == id,ct);

            var member = details.FirstOrDefault();

            if (member is null)
                return null;
            //automapper
            var Vmodel = mapper.Map<Member, MemberIndexViewModel>(member);
            var ActiveMember = await _UOW.GetRepositorys<MemberShip>().FristorDefault(m => m.MemberId == id && m.EndDate > DateTime.Now,ct);
            if (ActiveMember is not null)
            {
                Vmodel.PlanName = ActiveMember.Plan.Name;
                Vmodel.JoinDate = ActiveMember.CreatedAt;
             }

            return Vmodel;
          }

        public async Task<MemberToUpdateViewModel> GetmemberToUpdate(int id, CancellationToken ct)
        {
            var member =await _UOW.GetRepositorys<Member>().GetById(id, ct);
            if (member is null) return null;
            return mapper.Map<Member, MemberToUpdateViewModel>(member);
        }

        // Get the member linked to this user by applicationUserId not id to increase privicy.
        public async Task<MemberIndexViewModel?> GetMemberDetailsByApplicationUserIdAsync(string applicationUserId, CancellationToken ct = default)
        {
            var member = await _UOW.GetRepositorys<Member>()
        .FristorDefault(m => m.ApplicationUserId == applicationUserId, ct);

            if (member is null)
                return null;

            return await GetMemberDetailsById(member.Id, ct);
        }

        public async Task<bool> IsMemberInTrainerSessionsAsync(int memberId, string applicationUserId, CancellationToken ct = default)
        {
            var booking = await _UOW.GetRepositorys<Booking>().FristorDefault(
                     b => b.MemberId == memberId &&
                          b.Session.Trainer.TrainerApplicationUserId == applicationUserId,
                     ct);

            return booking is not null;
        }
    }
}

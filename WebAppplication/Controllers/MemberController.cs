using GymManagment.Busniess.Attatchments;
using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.Services.MemberServices;
using GymManagment.Busniess.ViewModel.member;
using GymManagment.DataAccess.AppDpContext;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace GymManagmentPresentation.wwwroot
 {
    [Authorize]
    public class MemberController : Controller
    {
        protected IMemberServices memberServices;
        private readonly IAttatchmentServices _attatchmentServices;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDpContext _context;
        public MemberController(IMemberServices _memberServices,IAttatchmentServices attatchmentServices,UserManager<ApplicationUser> userManager,
            AppDpContext context)
        {
            this.memberServices = _memberServices;
            _attatchmentServices = attatchmentServices;
            _userManager = userManager;
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct)
        {
            var applicationUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(applicationUserId))
                return Forbid();

            MemberIndexViewModel? member = null;

            // Admin can view members from all branches.
            if (User.HasClaim("Permission", "branches.manage"))
            {
                member = await memberServices.GetMemberDetailsById(id, ct);
            }
            // Receptionist can view members from their branch only.
            else if (User.HasClaim("Permission", "members.read"))
            {
                var currentUser = await _userManager.GetUserAsync(User);

                if (currentUser?.BranchId is null)
                    return Forbid();

                member = await memberServices.GetMemberDetailsById(id, ct, currentUser.BranchId.Value);
            }
            // Trainer can view members linked to their sessions.
            else if (User.IsInRole("Trainer") && User.HasClaim("Permission", "sessions.read"))
            {
                var canViewMember = await memberServices.IsMemberInTrainerSessionsAsync(id, applicationUserId, ct);

                if (!canViewMember)
                    return Forbid();

                member = await memberServices.GetMemberDetailsById(id, ct);
            }
            // Member can access their own picture only.
            else if (User.IsInRole("Member"))
            {
                member = await memberServices.GetMemberDetailsByApplicationUserIdAsync(applicationUserId, ct);

                if (member is null)
                    return NotFound();

                if (member.Id != id)
                    return Forbid();
            }
            else
            {
                return Forbid();
            }

            if (member is null || string.IsNullOrEmpty(member.Photo))
                return NotFound();

            var result = _attatchmentServices.Get(member.Photo, "MembersPhoto");
            if (result is null)
                return NotFound();
            // Return the image file to the browser using its stream and content type.
            return File(
                result.Value.stream,//محتوي الصوره  
                result.Value.contentType);//نوع الصوره 
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            // Admin with branches.manage can view all members.
            if (User.HasClaim("Permission", "branches.manage"))
            {
                var allMembers = await memberServices.GetAll(ct);
                return View(allMembers);
            }

            // Member can access their own profile only.
            if (User.IsInRole("Member"))
            {
                var applicationUserId =
                    User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(applicationUserId))
                    return Forbid();

                var ownMember =
                    await memberServices.GetMemberDetailsByApplicationUserIdAsync(
                        applicationUserId,
                        ct);

                if (ownMember is null)
                    return NotFound();

                return RedirectToAction(
                    nameof(MemberDetails),
                    new { id = ownMember.Id });
            }

            // Receptionist can view members from their assigned branch only.
            if (User.HasClaim("Permission", "members.read"))
            {
                var currentUser = await _userManager.GetUserAsync(User);

                if (currentUser?.BranchId is null)
                    return Forbid();

                var branchMembers = await memberServices.GetAll(
                    ct,
                    currentUser.BranchId.Value);

                return View(branchMembers);
            }

            // Trainer can view members linked to their sessions only.
            if (User.IsInRole("Trainer") &&
                User.HasClaim("Permission", "sessions.read"))
            {
                var applicationUserId =
                    User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(applicationUserId))
                    return Forbid();

                var members = (await memberServices.GetAll(ct)).ToList();

                for (int i = members.Count - 1; i >= 0; i--)
                {
                    var canViewMember =
                        await memberServices.IsMemberInTrainerSessionsAsync(
                            members[i].Id,
                            applicationUserId,
                            ct);

                    if (!canViewMember)
                        members.RemoveAt(i);
                }

                return View(members);
            }

            return Forbid();
        }


        [HttpGet]
        [Authorize(Policy = "members.create")]
        public async Task<IActionResult> create(CancellationToken ct)
        {
            var model = new CreateMemberViewModel();

            // Admin with branches.manage can select a branch.
            if (User.HasClaim("Permission", "branches.manage"))
            {
                var branches = await _context.Branches
                    .AsNoTracking()
                    .Where(b => b.IsActive && !b.IsDeleted)
                    .OrderBy(b => b.Name)
                    .ToListAsync(ct);

                ViewBag.Branches = new SelectList(branches, "Id", "Name");

                return View(model);
            }

            // Get the currently logged-in user's account.
            var currentUser = await _userManager.GetUserAsync(User);

            // Ensure the current user exists and is assigned to a branch.
            if (currentUser?.BranchId is null)
                return Forbid();

            // Assign the current user's branch to the new member.
            model.BranchId = currentUser.BranchId.Value;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "members.create")]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel cm,CancellationToken ct)
        {
            // Check whether the current user can manage all branches.
            var canManageBranches =User.HasClaim("Permission", "branches.manage");

            if (canManageBranches)
            {
                // Validate the selected branch.
                var isValidBranch = await _context.Branches.AnyAsync(b => b.Id == cm.BranchId && b.IsActive && !b.IsDeleted ,ct);
                if (!isValidBranch)
                {
                    ModelState.AddModelError(nameof(cm.BranchId),
                        "Please select a valid active branch.");
                }
            }
            else
            {
                // Get the currently logged-in user's account.
                var currentUser = await _userManager.GetUserAsync(User);

                // Ensure the current user is assigned to a branch.
                if (currentUser?.BranchId is null)
                    return Forbid();

                // Verify that the user's branch is active.
                var isActiveBranch = await _context.Branches.AnyAsync(b => b.Id == currentUser.BranchId.Value &&b.IsActive &&!b.IsDeleted,ct);

                if (!isActiveBranch)
                    return Forbid();

                // Always assign the member to the current user's branch.
                cm.BranchId = currentUser.BranchId.Value;
            }

            // Check whether the email already exists.
            if (!string.IsNullOrWhiteSpace(cm.Email) && await memberServices.IsEmailExistAsync(cm.Email))
            {
                ModelState.AddModelError(nameof(cm.Email),"Email already exists.");

                TempData["Error"] = "This email is already registered!";
            }

            // Check whether the phone number already exists.
            if (!string.IsNullOrWhiteSpace(cm.Phone) &&await memberServices.IsPhoneExistAsync(cm.Phone))
            {
                ModelState.AddModelError(nameof(cm.Phone),"Phone already exists.");

                TempData["Error"] = "This phone number is already registered!";
            }

            // Return to the form if validation fails.
            if (!ModelState.IsValid)
            {
                if (canManageBranches)await LoadActiveBranchesAsync(cm.BranchId, ct);

                return View(nameof(create), cm);
            }

            var result = await memberServices.Create(cm, ct);

            if (result)
            {
                TempData["Success"] = "Member Created Success";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Failed to create member.";

            if (canManageBranches)
                await LoadActiveBranchesAsync(cm.BranchId, ct);

            return View(nameof(create), cm);
        }


        [HttpGet]
        [Authorize(Policy = "members.update")]
        public async Task<IActionResult> EditMember(int id, CancellationToken ct)
        {
            // Admin with branches.manage can access members from all branches.
            if (!User.HasClaim("Permission", "branches.manage"))
            {
                // get user that try to login now
                var currentUser = await _userManager.GetUserAsync(User);
                // Ensure the current user exists and is assigned to a branch.
                if (currentUser?.BranchId is null) return Forbid();

                //  get the Details of currentUser 
                var member = await memberServices.GetMemberDetailsById(id,ct,currentUser.BranchId.Value);

                if (member is null)
                    return NotFound();
            }

            var result = await memberServices.GetmemberToUpdate(id, ct);

            if (result is null)
                return NotFound();

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "members.update")]
        public async Task<IActionResult> EditMember( [FromRoute] int id,MemberToUpdateViewModel member,CancellationToken ct)
        {
            // Admin with branches.manage can update members from all branches.
            if (!User.HasClaim("Permission", "branches.manage"))
            {
                // Get the currently logged-in user's account.
                var currentUser = await _userManager.GetUserAsync(User);

                // Ensure the current user exists and is assigned to a branch.
                if (currentUser?.BranchId is null)
                    return Forbid();

                //  get the Details of currentUser 
                var existingMember = await memberServices.GetMemberDetailsById(id,ct,currentUser.BranchId.Value);

                if (existingMember is null)
                    return NotFound();
            }

            // Validate the submitted data before updating the member.
            if (!ModelState.IsValid)
                return View(member);

            var result = await memberServices.UpdateModelbyid(id, member, ct);

            if (result)
            {
                TempData["Success"] = "Member Updates Success";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Failed to Updated Member.";
            return View(member);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var applicationUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(applicationUserId))
                return Forbid();

            // Admin can view members from all branches.
            if (User.HasClaim("Permission", "branches.manage"))
            {
                var member = await memberServices.GetMemberDetailsById(id, ct);

                if (member is null)
                    return NotFound();

                return View(member);
            }

            // Receptionist can view members from their assigned branch only.
            if (User.HasClaim("Permission", "members.read"))
            {
                var currentUser = await _userManager.GetUserAsync(User);

                if (currentUser?.BranchId is null)
                    return Forbid();

                var member = await memberServices.GetMemberDetailsById(id, ct, currentUser.BranchId.Value);

                if (member is null)
                    return NotFound();

                return View(member);
            }

            // Trainer can view members linked to their sessions only.
            if (User.IsInRole("Trainer") &&
                User.HasClaim("Permission", "sessions.read"))
            {
                var canViewMember =
                    await memberServices.IsMemberInTrainerSessionsAsync(
                        id,
                        applicationUserId,
                        ct);

                if (!canViewMember)
                    return Forbid();

                var member = await memberServices.GetMemberDetailsById(id, ct);

                if (member is null)
                    return NotFound();

                return View(member);
            }

            // Member can view their own profile only.
            var ownMember =
                await memberServices.GetMemberDetailsByApplicationUserIdAsync(
                    applicationUserId,
                    ct);

            if (ownMember is null)
                return NotFound();

            // Prevent the member from viewing another member's profile.
            if (ownMember.Id != id)
                return Forbid();

            return View(ownMember);
        }
        [HttpGet]
        [Authorize(Policy = "members.read")]
        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            // Admin can view health records from all branches.
            if (User.HasClaim("Permission", "branches.manage"))
            {
                var resultHealth = await memberServices.GetHealthRecordV(id, ct);

                if (resultHealth is null)
                    return NotFound();

                return View(resultHealth);
            }

            // Receptionist can view health records from their assigned branch only.
            if (User.HasClaim("Permission", "members.read"))
            {
                var currentUser = await _userManager.GetUserAsync(User);

                if (currentUser?.BranchId is null)
                    return Forbid();

                var resultHealth = await memberServices.GetHealthRecordV(
                    id,
                    ct,
                    currentUser.BranchId.Value);

                if (resultHealth is null)
                    return NotFound();

                return View(resultHealth);
            }

            return Forbid();
        }

 
        [HttpGet]
        [Authorize(Policy = "members.delete")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            MemberIndexViewModel? member;

            // Admin with branches.manage can access members from all branches.
            if (User.HasClaim("Permission", "branches.manage"))
            {
                member = await memberServices.GetMemberDetailsById(id, ct);
            }
            else
            {
                // Get the currently logged-in user's account.
                var currentUser = await _userManager.GetUserAsync(User);

                // Ensure the current user exists and is assigned to a branch.
                if (currentUser?.BranchId is null)
                    return Forbid();

                // Verify that the requested member belongs to the current user's branch.
                member = await memberServices.GetMemberDetailsById(id,ct,currentUser.BranchId.Value);
            }

            // Prevent access if the member does not exist or belongs to another branch.
            if (member is null)
                return NotFound();

            return View(member);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "members.delete")]
        public async Task<IActionResult> DeleteConfirmes([FromRoute] int id,CancellationToken ct)
        {
            // Admin with branches.manage can delete members from all branches.
            if (!User.HasClaim("Permission", "branches.manage"))
            {
                // Get the currently logged-in user's account.
                var currentUser = await _userManager.GetUserAsync(User);

                // Ensure the current user exists and is assigned to a branch.
                if (currentUser?.BranchId is null)
                    return Forbid();

                // Verify that the requested member belongs to the current user's branch.
                var member = await memberServices.GetMemberDetailsById(id,ct,currentUser.BranchId.Value);

                // Prevent deletion if the member does not exist or belongs to another branch.
                if (member is null)
                    return NotFound();
            }

            // Delete the member only after authorization and branch validation.
            var deleted = await memberServices.RemoveMemberAsync(id, ct);

            if (deleted)
            {
                TempData["Successfully Massage"] = "Deleted Successfully";
            }
            else
            {
                TempData["Error Massage"] = "Failed to Delete Member";
            }

            return RedirectToAction(nameof(Index));
        }
        //helper method
        private async Task LoadActiveBranchesAsync(int? selectedBranchId,CancellationToken ct)
        {
            var branches = await _context.Branches
                .AsNoTracking()
                .Where(b => b.IsActive && !b.IsDeleted)
                .OrderBy(b => b.Name)
                .ToListAsync(ct);

            ViewBag.Branches = new SelectList(
                branches,
                "Id",
                "Name",
                selectedBranchId);
        }
    }
}

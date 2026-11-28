using GymManagment.Busniess.Authorization;
using GymManagment.Busniess.ViewModel.RoleViewModel;
 using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using GymManagment.Busniess.Entitys;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace GymManagmentPresentation.Controllers
{
    [Authorize(Policy = "roles.read")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
 
        public RoleController(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
         }

        public IActionResult Index()
        {
            var roles = _roleManager.Roles.ToList();

            return View(roles);
        }
        [HttpGet]
        [Authorize(Policy = "roles.manage")]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [Authorize(Policy = "roles.manage")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                ModelState.AddModelError("", "Role name is required.");
                return View();
            }

            roleName = roleName.Trim();

            if (await _roleManager.RoleExistsAsync(roleName))
            {
                ModelState.AddModelError("", "This role already exists.");
                return View();
            }

            var result = await _roleManager.CreateAsync(new IdentityRole(roleName));

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View();
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        [Authorize(Policy = "roles.manage")]
        public async Task<IActionResult> EditPermissions(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var role = await _roleManager.FindByIdAsync(id);

            if (role is null)
                return NotFound();

            var roleClaims = await _roleManager.GetClaimsAsync(role);

            var assignedPermissions = roleClaims
                .Where(c => c.Type == "Permission")
                .Select(c => c.Value)
                .ToHashSet();
            //و بيحطها في ليستAppPermissions الجزء دا بيجيب كل الصلاحياات اللي انا معرفها في ال 
            // في طريقه اسهل من دي بس طوليه
            var allPermissions = typeof(AppPermissions)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.IsLiteral && !f.IsInitOnly)
                .Select(f => (string)f.GetRawConstantValue()!)
                .ToList();

            var viewModel = new RolePermissionViewModel
            {
                RoleId = role.Id,
                RoleName = role.Name ?? string.Empty,

                Permissions = allPermissions
                    .Select(permission => new PermissionItemViewModel
                    {
                        Name = permission,
                        IsSelected = assignedPermissions.Contains(permission)
                    })
                    .ToList()
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "roles.manage")]
        public async Task<IActionResult> EditPermissions(RolePermissionViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.RoleId))
                return NotFound();

            var role = await _roleManager.FindByIdAsync(model.RoleId);

            if (role is null)
                return NotFound();

            if (model.Permissions is null)
            {
                ModelState.AddModelError("", "Invalid permissions data.");
                model.RoleName = role.Name ?? string.Empty;
                return View(model);
            }

            var validPermissions = typeof(AppPermissions)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.IsLiteral && !f.IsInitOnly)
                .Select(f => (string)f.GetRawConstantValue()!)
                .ToHashSet();

            if (model.Permissions.Any(p => p is null || string.IsNullOrWhiteSpace(p.Name) || !validPermissions.Contains(p.Name)))
            {
                ModelState.AddModelError("", "One or more permissions are invalid.");
                model.RoleName = role.Name ?? string.Empty;
                return View(model);
            }

            var selectedPermissions = model.Permissions
                .Where(p => p.IsSelected)
                .Select(p => p.Name)
                .Distinct()
                .ToHashSet();

            var existingClaims = await _roleManager.GetClaimsAsync(role);

            var existingPermissions = existingClaims
                .Where(c => c.Type == "Permission")
                .Select(c => c.Value)
                .ToHashSet();

            foreach (var permission in existingPermissions.Except(selectedPermissions))
            {
                var result = await _roleManager.RemoveClaimAsync(
                    role,
                    new System.Security.Claims.Claim("Permission", permission));

                if (!result.Succeeded)
                {
                    ModelState.AddModelError("", "Failed to update permissions.");
                    model.RoleName = role.Name ?? string.Empty;
                    return View(model);
                }
            }

            foreach (var permission in selectedPermissions.Except(existingPermissions))
            {
                var result = await _roleManager.AddClaimAsync(
                    role,
                    new System.Security.Claims.Claim("Permission", permission));

                if (!result.Succeeded)
                {
                    ModelState.AddModelError("", "Failed to update permissions.");
                    model.RoleName = role.Name ?? string.Empty;
                    return View(model);
                }
            }

            if (!existingPermissions.SetEquals(selectedPermissions))
            {
                var affectedUsers = await _userManager.GetUsersInRoleAsync(role.Name!);
                foreach (var user in affectedUsers)
                {
                    var stampResult = await _userManager.UpdateSecurityStampAsync(user);
                    if (!stampResult.Succeeded)
                    {
                        ModelState.AddModelError("", "Permissions changed, but some active sessions could not be invalidated.");
                        model.RoleName = role.Name ?? string.Empty;
                        return View(model);
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }
 
    }
}

using GymManagment.Busniess.Services.TrainerServices;
using GymManagment.Busniess.ViewModel.TrainerModel;
using Microsoft.AspNetCore.Authorization;
using GymManagment.Busniess.Entitys;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentPresentation.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class TrainerController : Controller
    {
        public readonly ITrainerService trainerService;
        private readonly UserManager<ApplicationUser> _userManager;
        public TrainerController(ITrainerService trainerService,UserManager<ApplicationUser> userManager)
        {
            this.trainerService = trainerService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var res = await trainerService.GetAllTrainersAsync();
            return View(res);
        }
        public async Task<IActionResult> Details(int id)
        {
            var trainer = await trainerService.GetTrainerDetailsAsync(id);
            if (trainer == null)
            {
                TempData["Error Massage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }
        [HttpGet]

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer == null)
            {
                TempData["Error Massage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel TTUVM, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(TTUVM);
            }
            var result = await trainerService.UpdateTrainerDetailsAsync(TTUVM, id, ct);
            if (result)
            {
                TempData["Success Massage"] = "Ttainer is Updated";
            }
            else
            {
                TempData["Fail Massage"] = "Failed to Updated";
            }
            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await trainerService.GetTrainerToUpdateAsync(id, ct);

            if (trainer == null)
            {
                TempData["Error Massage"] = "Trainer Is Not Found";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.trainerid = trainer.Id;

            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var deleted = await trainerService.RemoveTrainerAsync(id, ct);

            if (deleted)
            {
                TempData["Success Massage"] = "Trainer Deleted Successfully";
            }
            else
            {
                TempData["Error Massage"] = "Failed to Delete Trainer";
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTrainer(CreateTrainerViewModel CTv,   CancellationToken ct)
        {

            if (await trainerService.IsEmailExistAsync(CTv.Email))
            {
                ModelState.AddModelError(nameof(CTv.Email), "Email already exists");
            }

            if (await trainerService.IsPhoneExistAsync(CTv.Phone))
            {
                ModelState.AddModelError(nameof(CTv.Phone), "Phone already exists");
            }

            if (await _userManager.FindByEmailAsync(CTv.Email.Trim()) is not null)
            {
                ModelState.AddModelError(nameof(CTv.Email), "Email already registered");
            }

            if (!ModelState.IsValid)
            {
                return View(nameof(Create), CTv);
            }

            var user = new ApplicationUser
            {
                FirstName = CTv.Name.Trim(),
                LastName = "Trainer",
                UserName = CTv.Email.Trim(),
                Email = CTv.Email.Trim(),
                PhoneNumber = CTv.Phone.Trim()
            };

            var createUserResult = await _userManager.CreateAsync(user, CTv.Password);

            if (!createUserResult.Succeeded)
            {
                foreach (var error in createUserResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(nameof(Create), CTv);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Trainer");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(nameof(Create), CTv);
            }

            var trainerCreated = false;

            try
            {
                trainerCreated = await trainerService.CreateTrainerAsync(CTv,user.Id);
            }
            catch
            {
                await _userManager.DeleteAsync(user);
                throw;
            }

            if (!trainerCreated)
            {
                await _userManager.DeleteAsync(user);

                ModelState.AddModelError(
                    string.Empty,
                    "Failed to create trainer.");

                return View(nameof(Create), CTv);
            }

            TempData["Success"] = "Trainer and login account created successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}


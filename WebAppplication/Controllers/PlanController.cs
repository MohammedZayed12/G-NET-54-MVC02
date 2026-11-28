using GymManagment.Busniess.Services.PlanServices;
using GymManagment.Busniess.ViewModel.PlanView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
  
        private readonly IplanService _iplanService;
 
        public PlanController(IplanService iplanService)
        {
            _iplanService = iplanService;
        }
 
      
        [Authorize(Policy = "plans.read")]

        public async Task<IActionResult> Index()
        {
            var plans = await _iplanService.GetAllPlan();
            return View(plans);
        }

        [Authorize(Policy = "plans.read")]
        public async Task<IActionResult> details(int id)
        {
            var plan = await _iplanService.GetPlanById(id);
            if (plan == null)
            {
                //if the plan is not found,go back to the index page
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [Authorize(Policy = "plans.update")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var Plan = await _iplanService.GetToUpdatedPlan(id, ct);
            if (Plan == null)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(Plan);
        }

        [Authorize(Policy = "plans.update")]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatedPlanView UPV, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(UPV);
            }
            var PlanUpdated = await _iplanService.UpdatedPlan(id, UPV, ct);
            if (PlanUpdated.Success)
            {
                TempData["SuccessMessage"] = "Plan Is Updated";
                return RedirectToAction(nameof(Index));
            }
            TempData["FailMessage"] = PlanUpdated.Error;
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = "plans.update")]
        [HttpGet]
        public async Task<IActionResult> Activation(CancellationToken ct)
        {
            var result = await _iplanService.GetAllPlan(ct);
            return View(result);
        }

        [Authorize(Policy = "plans.update")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Activation(int id, CancellationToken ct)
        {
            var planactivation = await _iplanService.Activation(id, ct);
            if (!planactivation)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "plans.delete")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _iplanService.DeletePlan(id, ct);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

         [HttpGet]
        [Authorize(Policy = "plans.create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Policy = "plans.create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePlanViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _iplanService.CreatePlan(model, ct);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "An unexpected error occurred.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Plan created successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}

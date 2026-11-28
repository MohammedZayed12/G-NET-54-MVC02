using GymManagment.Busniess.Services.MemberShipServices;
using GymManagment.Busniess.ViewModel.MemberShipViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentPresentation.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class MemberShipController : Controller
    {
        private readonly ImemberShipService ISS;

        public MemberShipController(ImemberShipService iSS)
        {
            ISS = iSS;
        }


        public async Task<IActionResult> Index()
        {
            var result = await ISS.GetActiveMembershipsAsync();
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await DropDownList(ct);
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                await DropDownList(ct);
                return View(model);
            };
            var result = await ISS.CreateMemberShipAsync(model, ct);
            if(result.Success)
            {
                TempData["SuccessMassage"] = "Membership created successfully.";
                return RedirectToAction(nameof(Index));
            }
            await DropDownList(ct);
            TempData["ErrorMassage"] = result.Error;
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            var result = await ISS.DeleteMemberShipAsync(id, ct);
            if(!result.Success)
            {
                TempData["ErrorMassage"] = result.Error;
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMassage"] = "Membership canceled successfully.";
            return RedirectToAction(nameof(Index));
        }

        #region Method Helpers
        private async Task DropDownList(CancellationToken ct)
        {
            ViewBag.plans = new SelectList(await ISS.GetPlanSelectListAsync(ct),"Id","Name");
            ViewBag.members = new SelectList(await ISS.GetMemberSelectListAsync(ct), "Id", "Name");

        }
        #endregion
    }
}

using GymManagment.Busniess.Services.BookingService;
using GymManagment.Busniess.Services.MemberServices;
using GymManagment.Busniess.Services.SessionServices;
using GymManagment.Busniess.ViewModel.BookingViewModel;
using GymManagment.Busniess.ViewModel.SessionViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace GymManagmentPresentation.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        public IsessionServices _Isession;
        private readonly IBookingService _bookingService;
        private readonly IMemberServices _memberServices;

        public SessionController(IsessionServices Isession,IBookingService bookingService,IMemberServices memberServices)
        {
            _Isession = Isession;
            _bookingService = bookingService;
            _memberServices = memberServices;
        }

        [Authorize(Policy = "sessions.read")]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _Isession.GetAllSession(ct);
            return View(sessions);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await _Isession.GetSessionByid(id, ct);
            if (result.Success) return View(result.Value);
            else
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Policy = "sessions.manage")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var trainers = await _Isession.GetTrainers();
            var categoriy = await _Isession.GetCategory();

            ViewBag.Trainers = trainers
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name ?? "Unknown Trainer"
                })
                .ToList();

            ViewBag.Categories = categoriy
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name ?? "Unknown Category"
                })
                .ToList();

            return View();
        }

        [Authorize(Policy = "sessions.manage")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel cs, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                var trainers = await _Isession.GetTrainers();
                var categoriy = await _Isession.GetCategory();

                ViewBag.Trainers = trainers.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name }).ToList();
                ViewBag.Categories = categoriy.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToList();
                return View(cs);
            }

            var result = await _Isession.CreateSession(cs, ct);
            if (result != null && result.Success)
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var trainers = await _Isession.GetTrainers();
                var categoriy = await _Isession.GetCategory();

                ViewBag.Trainers = trainers.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name }).ToList();
                ViewBag.Categories = categoriy.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToList();
                TempData["ErrorMessage"] = result?.Error ?? "An unknown error occurred.";
            }

            return View(cs);
        }
        [Authorize(Policy = "sessions.manage")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var res = await _Isession.GetSessionToUpdate(id, ct);

            var trainers = await _Isession.GetTrainers();
            var categoriy = await _Isession.GetCategory();
            if (res.Success)
            {
                // Convert trainers into SelectListItem objects for the Trainer dropdown
                ViewBag.Trainers = trainers.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name }).ToList();
                ViewBag.Categories = categoriy.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToList();

                return View(res.Value);
            }
            else
            {
                TempData["ErrorMessage"] = res.Error;
                return RedirectToAction(nameof(Index));
            }
        }
        [Authorize(Policy = "sessions.manage")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel USVM, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                var trainers = await _Isession.GetTrainers();
                var categoriy = await _Isession.GetCategory();

                ViewBag.Trainers = trainers.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name }).ToList();
                ViewBag.Categories = categoriy.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToList();

                return View(USVM);
            }

            var Updated = await _Isession.UpdateSession(id, USVM, ct);
            if (Updated.Success)
            {
                TempData["SuccessMessage"] = "Session Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = Updated.Error;
                var trainers = await _Isession.GetTrainers();
                var categoriy = await _Isession.GetCategory();
                ViewBag.Trainers = trainers.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name }).ToList();
                ViewBag.Categories = categoriy.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToList();
                return View(USVM);
            }
        }
        [Authorize(Policy = "sessions.manage")]
        [HttpGet]
        public async Task<IActionResult>Delete(int id,CancellationToken ct)
        {
            var sesssion = await _Isession.GetSessionByid(id, ct);
            if (sesssion.Success)
            {
                return View(sesssion.Value);
            }
            else
            {
                TempData["ErrorMessage"] = sesssion.Error;
                return RedirectToAction(nameof(Index));
            }
        }
        [Authorize(Policy = "sessions.manage")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var delete = await _Isession.RemoveSessionAsync(id, ct);
            if (delete.Success)
            {
                TempData["SuccessMessage"] = "The Deleted Is Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                 TempData["ErrorMessage"] = delete.Error;
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "sessions.book")]
        public async Task<IActionResult> Book(int id, CancellationToken ct)
        {
            // Get the ID of the currently logged-in user.
            var applicationUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(applicationUserId))
                return Forbid();
            // Get the member linked to the current account.
            var member =
                await _memberServices.GetMemberDetailsByApplicationUserIdAsync(applicationUserId,ct);

            if (member is null)
            {
                TempData["ErrorMessage"] =
                    "Your account is not linked to a member profile.";

                return RedirectToAction(nameof(Index));
            }

            var bookingResult = await _bookingService.CreateBooking(new CreateBookingViewModel
               {
                   Sessionid = id,
                   memberid = member.Id
               },ct);

            if (bookingResult.Success)
            {
                TempData["SuccessMessage"] =
                    "Session booked successfully.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    bookingResult.Error ?? "Failed to book the session.";
            }

            return RedirectToAction(nameof(Index));

        }

    }

}



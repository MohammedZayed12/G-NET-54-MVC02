using System.Security.Claims;
using GymManagment.Busniess.Entitys;
using GymManagment.DataAccess.AppDpContext;
using GymManagement.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    [Authorize]
    public class PortalController : Controller
    {
        private readonly AppDpContext _context;
        private readonly QrTokenService _qr;

        public PortalController(AppDpContext context, QrTokenService qr)
        {
            _context = context;
            _qr = qr;
        }

        [Authorize(Policy = "member.dashboard.read")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var member = await _context.Set<Member>()
                .Include(m => m.memberShips!)
                .ThenInclude(s => s.Plan)
                .FirstOrDefaultAsync(m => m.ApplicationUserId == userId && !m.IsDeleted);

            if (member is null)
            {
                ViewBag.Unlinked = true;
                return View();
            }

            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var membership = member.memberShips?
                .Where(s => s.EndDate >= now)
                .OrderByDescending(s => s.EndDate)
                .FirstOrDefault();

            var checkIns = await _context.GymCheckIns.AsNoTracking()
                .Where(c => c.MemberId == member.Id)
                .OrderByDescending(c => c.CheckInAt)
                .Take(12)
                .ToListAsync();

            var bookings = await _context.Bookings.AsNoTracking()
                .Include(b => b.Session)
                .ThenInclude(s => s.Trainer)
                .Where(b => b.MemberId == member.Id && !b.IsDeleted)
                .OrderBy(b => b.Session.StartDate)
                .ToListAsync();

            var attended = bookings.Count(b => b.IsAttended);
            var missed = bookings.Count(b => !b.IsAttended && b.Session.EndDate < now);
            var upcoming = bookings.Count - attended - missed;

            ViewBag.MemberName = member.Name;
            ViewBag.QrToken = _qr.Create(member.Id, TimeSpan.FromMinutes(15));
            ViewBag.Membership = membership;
            ViewBag.CheckIns = checkIns;
            ViewBag.Bookings = bookings;
            ViewBag.Attended = attended;
            ViewBag.Missed = missed;
            ViewBag.Upcoming = upcoming;
            ViewBag.MonthCheckIns = checkIns.Count(c => c.CheckInAt >= monthStart);
            ViewBag.Streak = Streak(checkIns.Select(c => c.CheckInAt.Date).Distinct().OrderByDescending(d => d).ToList(), now.Date);
            ViewBag.Notifications = await _context.Notifications.AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(6)
                .ToListAsync();
            return View();
        }

        [Authorize(Policy = "plans.read")]
        public async Task<IActionResult> Subscribe(int id)
        {
            var plan = await _context.Plans.Include(p => p.Features).FirstOrDefaultAsync(p => p.Id == id);
            if (plan is null)
                return NotFound();
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "plans.read")]
        public async Task<IActionResult> Subscribe(int id, string method)
        {
            var normalizedMethod = method?.Trim().ToLowerInvariant();
            if (normalizedMethod is not ("cash" or "paymob"))
            {
                return BadRequest();
            }

            var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "This plan is not available.";
                return RedirectToAction("Index", "Home");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var member = await _context.Set<Member>().FirstOrDefaultAsync(m => m.ApplicationUserId == userId);
            if (member is null)
                return Forbid();

            var canTakeCash = normalizedMethod == "cash"
                && User.HasClaim("Permission", "payments.create");
            if (normalizedMethod == "cash" && !canTakeCash)
                return Forbid();

            var now = DateTime.UtcNow;

            var already = await _context.memberShips.AnyAsync(m =>
                m.MemberId == member.Id && m.PlanId == plan.Id && m.EndDate >= now);
            if (already)
            {
                TempData["ErrorMessage"] = "You already have an active subscription for this plan. Renewing extends it from the current end date at reception.";
                return RedirectToAction(nameof(Index));
            }

            var payment = new PaymentRecord
            {
                MemberId = member.Id,
                PlanId = plan.Id,
                Amount = plan.Price,
                Status = PaymentRecord.Pending,
                Method = normalizedMethod == "cash" ? "Cash" : "Paymob",
                CreatedAt = now
            };

            if (canTakeCash)
            {
                payment.MarkPaid("Cash", $"CSH-{now:yyyyMMddHHmmss}", now);
                var currentEnd = await _context.memberShips
                    .Where(m => m.MemberId == member.Id && m.PlanId == plan.Id && m.EndDate >= now)
                    .Select(m => (DateTime?)m.EndDate)
                    .MaxAsync();
                var start = currentEnd ?? now;
                _context.memberShips.Add(new MemberShip
                {
                    MemberId = member.Id,
                    PlanId = plan.Id,
                    StartDate = start,
                    EndDate = start.AddDays(plan.DurationDays),
                    CreatedAt = now
                });
            }

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = payment.Status == PaymentRecord.Paid
                ? "Cash payment recorded and the subscription is active."
                : "Order created. The subscription stays pending until Paymob confirms the payment.";
            return RedirectToAction(nameof(Index));
        }

        private static int Streak(List<DateTime> days, DateTime today)
        {
            if (days.Count == 0)
                return 0;

            var cursor = days[0] == today || days[0] == today.AddDays(-1) ? days[0] : DateTime.MinValue;
            if (cursor == DateTime.MinValue)
                return 0;

            var streak = 1;
            for (var i = 1; i < days.Count; i++)
            {
                if (days[i] == cursor.AddDays(-1))
                {
                    streak++;
                    cursor = days[i];
                }
                else break;
            }
            return streak;
        }
    }
}

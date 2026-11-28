using System.Security.Claims;
using GymManagment.Busniess.Entitys;
using GymManagment.DataAccess.AppDpContext;
using GymManagement.Hubs;
using GymManagement.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    [Authorize(Policy = "attendance.scan")]
    public class AttendanceController : Controller
    {
        private readonly AppDpContext _context;
        private readonly QrTokenService _qr;
        private readonly UserManager<ApplicationUser> _users;
        private readonly IHubContext<NotificationHub> _hub;

        public AttendanceController(
            AppDpContext context,
            QrTokenService qr,
            UserManager<ApplicationUser> users,
            IHubContext<NotificationHub> hub)
        {
            _context = context;
            _qr = qr;
            _users = users;
            _hub = hub;
        }

        public async Task<IActionResult> Scan()
        {
            var branchId = await CurrentBranchIdAsync();
            if (branchId is null)
                return Forbid();

            ViewBag.BranchName = await CurrentBranchNameAsync(branchId.Value);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Scan(string token)
        {
            var branchId = await CurrentBranchIdAsync();
            if (branchId is null)
                return Forbid();

            ViewBag.BranchName = await CurrentBranchNameAsync(branchId.Value);
            if (!_qr.TryRead(token, out var memberId, out var error))
            {
                ViewBag.ScanError = error;
                return View();
            }

            var member = await _context.Set<Member>()
                .FirstOrDefaultAsync(m => m.Id == memberId && !m.IsDeleted);
            if (member is null)
            {
                ViewBag.ScanError = "No member matches this QR code.";
                return View();
            }

            if (member.BranchId != branchId.Value)
            {
                ViewBag.ScanError = "This member belongs to a different branch.";
                return View();
            }

            var now = DateTime.UtcNow;
            var today = now.Date;
            var hasMembership = await _context.memberShips.AnyAsync(m =>
                m.MemberId == member.Id && m.StartDate <= now && m.EndDate >= now);

            var already = await _context.GymCheckIns.AnyAsync(c =>
                c.MemberId == member.Id && c.CheckInAt >= today && c.CheckInAt < today.AddDays(1));

            GymCheckIn checkIn;
            try
            {
                checkIn = GymCheckIn.Record(member.Id, branchId.Value, now, User.FindFirstValue(ClaimTypes.NameIdentifier), hasMembership, already);
            }
            catch (InvalidOperationException ex)
            {
                ViewBag.ScanError = ex.Message;
                ViewBag.MemberName = member.Name;
                return View();
            }

            var sessionsMarked = await MarkRunningSessionsAsync(member.Id, branchId.Value, now);
            _context.GymCheckIns.Add(checkIn);

            if (!string.IsNullOrEmpty(member.ApplicationUserId))
            {
                _context.Notifications.Add(new AppNotification
                {
                    UserId = member.ApplicationUserId,
                    Type = "attendance.recorded",
                    Payload = $"Checked in at {ViewBag.BranchName}. Sessions marked: {sessionsMarked}.",
                    CreatedAt = now
                });
            }

            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(member.ApplicationUserId))
            {
                await _hub.Clients.Group($"user-{member.ApplicationUserId}")
                    .SendAsync("attendanceUpdated", new
                    {
                        member = member.Name,
                        sessionsMarked,
                        at = now.ToString("HH:mm")
                    });
            }

            await _hub.Clients.Group($"staff-scans-{branchId.Value}")
                .SendAsync("scanResult", new { ok = true, member = member.Name, sessionsMarked });

            ViewBag.ScanSuccess = sessionsMarked > 0
                ? $"{member.Name} is checked in. {sessionsMarked} course session(s) were marked attended."
                : $"{member.Name} is checked in for today.";
            ViewBag.MemberName = member.Name;
            return View();
        }

        private async Task<int> MarkRunningSessionsAsync(int memberId, int branchId, DateTime now)
        {
            var bookings = await _context.Bookings
                .Include(b => b.Session)
                .ThenInclude(s => s.Trainer)
                .Where(b => b.MemberId == memberId && !b.IsAttended && !b.IsDeleted)
                .ToListAsync();

            var marked = 0;
            foreach (var booking in bookings)
            {
                var session = booking.Session;
                if (session is null || session.IsDeleted)
                    continue;

                var opens = session.StartDate.AddMinutes(-10);
                var trainerBranch = session.Trainer?.BranchId;
                var sameBranch = trainerBranch is null || trainerBranch == branchId;
                if (!sameBranch || now < opens || now > session.EndDate)
                    continue;

                booking.IsAttended = true;
                booking.UpdatedAt = now;
                marked++;
            }

            return marked;
        }

        private async Task<int?> CurrentBranchIdAsync()
        {
            var user = await _users.GetUserAsync(User);
            if (user?.BranchId is not int branchId)
                return null;

            var isActiveBranch = await _context.Branches
                .AnyAsync(b => b.Id == branchId && b.IsActive && !b.IsDeleted);

            return isActiveBranch ? branchId : null;
        }

        private async Task<string> CurrentBranchNameAsync(int branchId)
        {
            return await _context.Branches
                .Where(b => b.Id == branchId)
                .Select(b => b.Name)
                .FirstAsync();
        }
    }
}

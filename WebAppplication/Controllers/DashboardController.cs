using GymManagment.Busniess.Entitys;
using GymManagment.DataAccess.AppDpContext;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    [Authorize(Policy = "members.read")]
    public class DashboardController : Controller
    {
        private readonly AppDpContext _context;

        public DashboardController(AppDpContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var today = now.Date;

            var activeMembers = await _context.memberShips.AsNoTracking()
                .Where(m => m.StartDate <= now && m.EndDate >= now)
                .Select(m => m.MemberId)
                .Distinct()
                .CountAsync();

            var newMembers = await _context.Set<Member>().AsNoTracking()
                .CountAsync(m => m.joindate >= monthStart && !m.IsDeleted);

            var todayCheckIns = await _context.GymCheckIns.AsNoTracking()
                .CountAsync(c => c.CheckInAt >= today && c.CheckInAt < today.AddDays(1));

            var paidThisMonth = await _context.Payments.AsNoTracking()
                .Where(p => p.Status == PaymentRecord.Paid && p.PaidAt >= monthStart)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var plans = await _context.Plans.AsNoTracking()
                .Select(p => new { p.Id, p.Name, p.Price })
                .ToListAsync();

            var memberships = await _context.memberShips.AsNoTracking()
                .Where(m => m.StartDate >= now.AddMonths(-5))
                .Select(m => new { m.PlanId, m.StartDate })
                .ToListAsync();

            var labels = Enumerable.Range(0, 6)
                .Select(i => monthStart.AddMonths(-5 + i))
                .ToList();

            var revenue = labels.Select(month =>
            {
                var next = month.AddMonths(1);
                return memberships
                    .Where(m => m.StartDate >= month && m.StartDate < next)
                    .Sum(m => plans.FirstOrDefault(p => p.Id == m.PlanId)?.Price ?? 0);
            }).ToList();

            if (paidThisMonth > 0 && labels.Last().Month == now.Month)
                revenue[^1] = paidThisMonth;

            var branches = await _context.Branches.AsNoTracking()
                .Where(b => b.IsActive && !b.IsDeleted)
                .Select(b => new { b.Id, b.Name })
                .ToListAsync();

            var checkIns = await _context.GymCheckIns.AsNoTracking()
                .Where(c => c.CheckInAt >= monthStart)
                .Select(c => new { c.BranchId, c.CheckInAt })
                .ToListAsync();

            var planCounts = plans.Select(p => memberships.Count(m => m.PlanId == p.Id)).ToList();
            var hours = Enumerable.Range(6, 16)
                .Select(hour => checkIns.Count(c => c.CheckInAt.Hour == hour))
                .ToList();

            ViewBag.ActiveMembers = activeMembers;
            ViewBag.NewMembers = newMembers;
            ViewBag.TodayCheckIns = todayCheckIns;
            ViewBag.Revenue = paidThisMonth > 0 ? paidThisMonth : revenue.LastOrDefault();
            ViewBag.RevenueLabels = labels.Select(d => d.ToString("MMM")).ToList();
            ViewBag.RevenueValues = revenue;
            ViewBag.BranchLabels = branches.Select(b => b.Name).ToList();
            ViewBag.BranchValues = branches.Select(b => checkIns.Count(c => c.BranchId == b.Id)).ToList();
            ViewBag.PlanLabels = plans.Select(p => p.Name).ToList();
            ViewBag.PlanValues = planCounts;
            ViewBag.HourLabels = Enumerable.Range(6, 16).Select(h => $"{h}:00").ToList();
            ViewBag.HourValues = hours;
            return View();
        }
    }
}

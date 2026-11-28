using System.Diagnostics;
using GymManagment.Busniess.ViewModel.HomeViewModel;
using GymManagment.DataAccess.AppDpContext;
using GymManagmentPresentation.ErrorViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDpContext _context;

        public HomeController(AppDpContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var now = DateTime.UtcNow;
            var branches = await _context.Branches.AsNoTracking()
                .Where(b => b.IsActive && !b.IsDeleted)
                .Include(b => b.BranchFeatures)
                .ThenInclude(link => link.Feature)
                .OrderBy(b => b.Name)
                .ToListAsync();

            var plans = await _context.Plans.AsNoTracking()
                .Include(p => p.Features)
                .OrderBy(p => p.Price)
                .ToListAsync();

            var model = new HomePageViewModel
            {
                MemberCount = await _context.Set<GymManagment.Busniess.Entitys.Member>().CountAsync(m => !m.IsDeleted),
                TrainerCount = await _context.Set<GymManagment.Busniess.Entitys.Trainer>().CountAsync(t => !t.IsDeleted),
                ActiveMemberships = await _context.memberShips.CountAsync(m => m.EndDate >= now),
                BranchCount = branches.Count,
                Branches = branches.Select(b => new BranchCardViewModel
                {
                    Name = b.Name,
                    Address = b.Address,
                    Phone = b.Phone,
                    WorkingHours = b.WorkingHours,
                    MapUrl = b.MapUrl,
                    ImageUrl = string.IsNullOrWhiteSpace(b.ImageUrl) ? "/images/branch-nasr.jpg" : b.ImageUrl,
                    Features = b.BranchFeatures
                        .Where(link => link.Feature != null)
                        .Select(link => new FeatureBadgeViewModel
                        {
                            Name = link.Feature.Name,
                            Icon = link.Feature.Icon
                        }).ToList()
                }).ToList(),
                Plans = plans.Select(p => new PlanCardViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    DurationDays = p.DurationDays,
                    IsActive = p.IsActive,
                    Features = p.Features
                        .OrderBy(f => f.Label)
                        .Select(f => f.ValueType == "boolean"
                            ? f.Label
                            : $"{f.Label}: {f.Value}")
                        .ToList()
                }).ToList()
            };

            return View(model);
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

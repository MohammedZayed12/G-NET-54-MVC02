using GymManagment.DataAccess.AppDpContext;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    [Authorize(Policy = "branches.read")]
    public class BranchController : Controller
    {
        private readonly AppDpContext _context;

        public BranchController(AppDpContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var branches = await _context.Branches.AsNoTracking()
                .Where(b => !b.IsDeleted)
                .Include(b => b.BranchFeatures)
                .ThenInclude(link => link.Feature)
                .OrderBy(b => b.Name)
                .ToListAsync();
            return View(branches);
        }
    }
}

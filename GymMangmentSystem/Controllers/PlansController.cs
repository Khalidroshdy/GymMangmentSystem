using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystemGroup03.Controllers
{
    public class PlansController : Controller
    {
        private readonly GymDbContext _dbContext = new GymDbContext();

        public async Task<IActionResult> Index()
        {
            var plans = await _dbContext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
using GymSystem.Contexts;
using GymSystem.Migrations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    public class PlanController : Controller
    {
        private GymDbContexts dbContext =new();

        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return View(plans);
        }


    }
}

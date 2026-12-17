using GymSystem.Contexts;
using GymSystem.Migrations;
using GymSystem.Repositories.Interfaces;
using GymSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    public class PlanController : Controller
    {
        // private GymDbContexts dbContext =new();
        public readonly IPlanRepository _planRepository;
        public readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index()
        {
        var plans = await _planRepository.GetAllAsync();

            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Name = p.Name,
                Price = p.Price,

            });
            return View(planViewModels);
        }

        #region Edit

        #region Get
        [HttpGet]

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id , ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));
            }
            var HasCurrentMembershipAsync =
                await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if(HasCurrentMembershipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));
            }

            var ViewModel = new UpdateViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(ViewModel);



        }
        #endregion

        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit([FormRoute] int id, UpdateViewModel updatedplan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedplan);
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));
            }
            var HasCurrentMembershipAsync =
                await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasCurrentMembershipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));
            }
            // Modification 

            plan.Description = updatedplan.Description;
            plan.Price = updatedplan.Price;
            plan.DurationDays = updatedplan.DurationDays;
            plan.UpdatedAt = DateTime.Now;
            var result = await _planRepository.UpdateAsync(ct) > 0;
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Failed To Update");
                return View(updatedplan);
            }
        }
        #endregion

        #endregion

    }
}

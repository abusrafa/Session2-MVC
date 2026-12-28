using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModel.Plan;

namespace GymSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository , IMembershipRepository membershipRepository)
        {
           _planRepository = planRepository;
           _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct : ct);
            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Name = p.Name,
                Price = p.Price,

            });
           // return View(planViewModels);
        }

        public async Task<UpdateViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive) return null;
            if(await HasCurrentMembershipsAsync(planId, ct)) return null;

            return new UpdateViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
  
        }

      
        public async Task<bool> UpdatePlanAsync(int planId, UpdateViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive) return false;
            if (await HasCurrentMembershipsAsync(planId, ct)) return false;
            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;
        }


        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || (plan.IsActive && await HasCurrentMembershipsAsync(planId, ct)))
                return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;

        }
        #region Helper Methods

        private async Task<bool> HasCurrentMembershipsAsync(int planId, CancellationToken ct)
        {
            var now = DateTime.Now;
            return await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > now, ct);
        }
    
        #endregion
    }
}

using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModel.Plan
{
    public class UpdateViewModel
    {

        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200,MinimumLength =5, ErrorMessage = "Description Must be between 5 and 200 chars")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Duration Days is required")]
        [Range(1, 365, ErrorMessage = "Duration Must be between 1 and 365 days")]
        [Display(Name = "Duration(Days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 10000, ErrorMessage = "Price Must be Greater than 0")]
        [Display(Name = "Price(EGP)")]
        public decimal Price { get; set; }
    }
}

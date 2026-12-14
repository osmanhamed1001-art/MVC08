using System.ComponentModel.DataAnnotations;

namespace GymManagementG04.PlanViewModel.Plan
{
    public class EditPlanVievmodel
    {
        [Display(Name ="Name")]
        public string PlanName { get; set; }

        [Required(ErrorMessage = "DurationDays is Required !")]
        [Range(1,365 , ErrorMessage = "DurationDays is Must Between 1 and 365!")]
        [Display(Name = "Duration(Days)")]

        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Description is Required !")]
        [StringLength(50,MinimumLength =5, ErrorMessage = "Description Length Between 5 And 200")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is Required !")]
        [Range (0.01, 10000 ,ErrorMessage = "Price Must Be Greater Than 0!")]
        [Display(Name = "Price( EGP)")]

        public decimal Price { get; set; }

    }
}

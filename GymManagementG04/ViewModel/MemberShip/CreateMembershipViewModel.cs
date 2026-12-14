using System.ComponentModel.DataAnnotations;

namespace GymManagementG04.ViewModel.MemberShip
{
    public class CreateMembershipViewModel
    {
        [Required(ErrorMessage ="Pleace Choose a plan")]
        [Display(Name ="plan")]
        public int PlanId { get; set; }
        [Required(ErrorMessage = "Pleace Choose a member")]
        [Display(Name = "member")]

        public int MemberId { get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date")]

        public DateTime? StartDate { get; set; }

    }
}

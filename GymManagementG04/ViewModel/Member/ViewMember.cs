using GymManagementG04.Entitys.Enums;

namespace GymManagementG04.PlanViewModel.Member
{
    public class ViewMember
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Gender { get; set; }
        public string? photo { get; set; }


    }
}

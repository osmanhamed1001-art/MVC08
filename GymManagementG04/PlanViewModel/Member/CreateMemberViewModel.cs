using GymManagementG04.Entitys.Enums;

namespace GymManagementG04.PlanViewModel.Member
{
    public class CreateMemberViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }

        public int BuildingNumber { get; set; }
        public string Street { get; set; }
        public string City { get; set; }


    }
}

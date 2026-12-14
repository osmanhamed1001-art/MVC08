namespace GymManagementG04.PlanViewModel.Trainer
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string DateOfBirth { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public int BuildingNumber { get; set; }
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Specialties { get; set; } = default!;
        public DateTime HireDate { get; set; }
    
}
}

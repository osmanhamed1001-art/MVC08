using AutoMapper;
using GymManagementG04.Entitys;
using GymManagementG04.PlanViewModel.Member;
using GymManagementG04.PlanViewModel.MemberShip;
using GymManagementG04.PlanViewModel.Trainer;
using GymManagementG04.ViewModel.MemberShip;
using GymManagementG04.ViewModel.Session;

namespace GymManagementG04.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();

            MapTrainer();

            MapMamberShip();

            MapSession();




        }






        private void MapSession()
        {

            CreateMap<Session, SessionViewModel>()
                .ForMember(D => D.TrainerName, opt => opt.MapFrom(s => s.Trainer.Name));

            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap< UpdateSessionViewModel, Session>();


        }


        private void MapMamberShip()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
             .ForMember(D => D.MemberName, opt => opt.MapFrom(s => s.Member.Name))
             .ForMember(D => D.PlanName, opt => opt.MapFrom(s => s.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();

        }
        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
             .ForMember(d => d.BuildingNumber, opt => opt.MapFrom(s => s.Address.BuildingNumber))
             .ForMember(d => d.Street, opt => opt.MapFrom(s => s.Address.Street))
             .ForMember(d => d.City, opt => opt.MapFrom(s => s.Address.City))
             .ForMember(d => d.Specialties, opt => opt.MapFrom(s => s.Specialities.ToString()))
             .ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => s.DateOfBrith.ToString("dd/MM/yyyy")))
             ;

            CreateMap<CreateTrainerViewModel, Trainer>()
                //.ForMember(D=>D.Specialities,opt=>opt.MapFrom(s=>s.Specialities))
                .ForMember(D => D.Address, opt => opt.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City


                }));


            CreateMap<Trainer, TrainerToUpdateViewModel>()
                    .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(s => s.Address.BuildingNumber))
                    .ForMember(D => D.City, opt => opt.MapFrom(s => s.Address.City))
                    .ForMember(D => D.Street, opt => opt.MapFrom(s => s.Address.Street));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                   .ForMember(D => D.Name, opt => opt.Ignore()).AfterMap((ser, desc) =>
                   {
                       desc.Address.BuildingNumber = ser.BuildingNumber;
                       desc.Address.Street = ser.Street;
                       desc.Address.City = ser.City;

                   }

                   );
        }
        private void MapMember()
        {
            CreateMap<Member, ViewMember>().ForMember(D => D.Gender, opt => opt.MapFrom(s => s.Gender.ToString()));

            CreateMap<Member, MemberDetailsView>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(s => s.Gender.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(s => $"{s.Address.BuildingNumber}-{s.Address.City}-{s.Address.Street}"))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(s => s.DateOfBrith.ToString()))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(s => s.Plans.Any() ? s.Plans.First().Plan.Name : null))
                .ForMember(D => D.MembershipStatus, opt => opt.MapFrom(s => s.Plans.Any() ? s.Plans.First().Status : null))
                .ForMember(D => D.MembershipStartDate, opt => opt.MapFrom(s => s.Plans.Any() ? s.Plans.First().StartDate.ToString() : null))
                .ForMember(D => D.MembershipEndDate, opt => opt.MapFrom(s => s.Plans.Any() ? s.Plans.First().EndDate.ToString() : null));

            CreateMap<Member, EditViewModel>()
                 .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(s => s.Address.BuildingNumber))
                 .ForMember(D => D.City, opt => opt.MapFrom(s => s.Address.City))
                 .ForMember(D => D.Street, opt => opt.MapFrom(s => s.Address.Street));

            CreateMap<CreateMemberViewModel, Member>()
                 .ForMember(D => D.Address, opt => opt.MapFrom(s => new Address { BuildingNumber = s.BuildingNumber, City = s.City, Street = s.Street }));

            CreateMap<EditViewModel, Member>().ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((scr, desc) =>
                {
                    desc.Address.BuildingNumber = scr.BuildingNumber;
                    desc.Address.City = scr.City;
                    desc.Address.Street = scr.Street;
                    desc.UpdateAt = DateTime.Now;


                });

        }
    }
}

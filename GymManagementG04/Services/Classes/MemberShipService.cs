using AutoMapper;
using GymManagementG04.Entitys;
using GymManagementG04.PlanViewModel.MemberShip;
using GymManagementG04.Repositorys.Interface;
using GymManagementG04.Services.Interface;
using GymManagementG04.ViewModel.MemberShip;
using System.Numerics;

namespace GymManagementG04.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        private readonly IplanRepository _iplanRepository;
        private readonly IMemberRepository _memberRepository;

        public MemberShipService( IMemberShipRepository memberShipRepository, IMapper mapper,IplanRepository iplanRepository,IMemberRepository memberRepository)
        {
            
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
            this._iplanRepository = iplanRepository;
            this._memberRepository = memberRepository;
        }

        public async Task<bool> CancelMemberShipAsync(int id, CancellationToken ct = default)
        {
           var memberShip=await _memberShipRepository.FirstOrDefaultAsync(mp => mp.Id == id && mp.EndDate > DateTime.Now,true,ct );

            if(memberShip is null) { return false; }

            if (memberShip.StartDate > DateTime.Now)
            {
               return await _memberShipRepository.DeleteAsync(memberShip, ct)>0;
            }
            else
            {
                memberShip.EndDate = DateTime.Now;
                memberShip.UpdateAt = DateTime.Now;
               return await _memberShipRepository.UpdateAsync(ct)>0;


            }
             


        }

        public async Task<bool> CreateMemberShipAsync(CreateMembershipViewModel createMembershipViewModel, CancellationToken ct)
        {

            if(!await _memberRepository.AnyAsync(m => m.Id == createMembershipViewModel.MemberId))return false;
          


            var plan=  await _iplanRepository.GetById(createMembershipViewModel.PlanId, ct);
            if(plan is null || !plan.IsActive)return false;

          var startdate=  createMembershipViewModel.StartDate ?? DateTime.Now;
            if(startdate.Date<DateTime.Now.Date)return false;

           var lastestend=await _memberShipRepository.GetLatestEndTime(createMembershipViewModel.MemberId, DateTime.Now, ct);

            if(lastestend.HasValue && startdate< lastestend.Value)
                startdate= lastestend.Value;

            var Membershaip = new MemberShip
            {
                PlanId= createMembershipViewModel.PlanId,   
                MemberId= createMembershipViewModel.MemberId,
                StartDate= startdate,
                EndDate= startdate.AddDays(plan.DurationDays)

            };

           return await _memberShipRepository.AddAsync(Membershaip, ct)>0;





        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default)
        {

         var memsh = await  _memberShipRepository.GetMemberShipMemberAndPlanAsync(ct: ct);

          return   _mapper.Map<IEnumerable<MemberShipViewModel>>(memsh);

           
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(CancellationToken ct = default)
        {
           
           var members= await _memberRepository.GetAllMemberAsync(ct);

            return  _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);

        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlanForDropDownAsync(CancellationToken ct = default)
        {
           var plans=await _iplanRepository.GetAllasnyc(p=>p.IsActive==true,ct);

            return _mapper.Map< IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}

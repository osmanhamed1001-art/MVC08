using GymManagementG04.Entitys;
using GymManagementG04.PlanViewModel.Member;
using GymManagementG04.Repositorys.Interface;
using GymManagementG04.Services.Interface;

namespace GymManagementG04.Services.Classes
{
    public class MemberService : IMemberServic
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<MemberDetailsView?> GetDetails(int id, CancellationToken ct = default)
        {
            var memberss=await _memberRepository.GetByIdAsync(id,ct);

            if(memberss is null) return null;

            var memberdetail = new MemberDetailsView ()
            {
                Id= memberss.Id,
                Name= memberss.Name,
                Email= memberss.Email,
                Phone= memberss.Phone,
                Gender= memberss.Gender.ToString(),
                DateOfBirth= memberss.DateOfBrith.ToString(),
                Address =$"{ memberss.Address.BuildingNumber}-{memberss.Address.Street}-{memberss.Address.City}"

            };
            return memberdetail;
        }

        async Task<IEnumerable<ViewMember>> IMemberServic.GetMemberasncy(CancellationToken ct=default)
        {
            var members = await _memberRepository.GetAllMemberAsync(ct);
          var viewmembers= members.Select(R => new ViewMember
            {
                Id = R.Id,
                Name=R.Name,
                Email=R.Email,
                Phone=R.Phone,
                photo=R.photo,
                Gender=R.Gender.ToString()
            });
            return viewmembers;
        }
    }
}

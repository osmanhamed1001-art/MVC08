using AutoMapper;
using AutoMapper.Execution;
using GymManagementG04.Entitys;
using GymManagementG04.PlanViewModel.Member;
using GymManagementG04.Repositorys.Interface;
using GymManagementG04.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using Member = GymManagementG04.Entitys.Member;

namespace GymManagementG04.Services.Classes
{
    public class MemberService : IMemberServic
    {
        private readonly IMapper _mapper;
        private readonly IMemberRepository _memberRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IMapper mapper,IMemberRepository memberRepository,IMemberShipRepository memberShipRepository,IAttachmentService attachmentService)
        {
            _mapper = mapper;
            _memberRepository = memberRepository;
           _memberShipRepository = memberShipRepository;
            this._attachmentService = attachmentService;
        }

        
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMemberViewModel, CancellationToken ct)
        {
            if (await _memberRepository.AnyAsync(M => M.Email == createMemberViewModel.Email)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == createMemberViewModel.Phone)) return false;
            //var member = new Member()
            //{
            //    Name = createMemberViewModel.Name,
            //    Email = createMemberViewModel.Email,
            //    Phone = createMemberViewModel.Phone,
            //    DateOfBrith = createMemberViewModel.DateOfBirth,
            //    Gender = createMemberViewModel.Gender,
            //    Address=new Address() { BuildingNumber=createMemberViewModel.BuildingNumber, Street= createMemberViewModel .Street,City= createMemberViewModel .City}

            //};
           using var stream= createMemberViewModel.PhotoFile.OpenReadStream();

            var photo = await _attachmentService.UpLoadAsync(stream, createMemberViewModel.PhotoFile.FileName, "MembersPictures",ct);

           var memberrrrrr=  _mapper.Map<Member>(createMemberViewModel);

            memberrrrrr.photo = photo;


            var result=    await  _memberRepository.GetAddAsync(memberrrrrr) >0;

            if (result == false)
            {
                _attachmentService.Delete(memberrrrrr.photo, "MembersPictures");
            }

            return result;



        }

        public async Task<MemberDetailsView?> GetDetails(int id, CancellationToken ct = default)
        {
            var memberss = await _memberRepository.GetMemberWithCurrentMemberShipAsync(id,DateTime.Now,ct);

            if(memberss is null) return null;


            

          var memberdetail= _mapper.Map<MemberDetailsView>(memberss);
            return memberdetail;
            //var memberdetail = new MemberDetailsView ()
            //{
            //    Id= memberss.Id,
            //    Name= memberss.Name,
            //    Email= memberss.Email,
            //    Phone= memberss.Phone,
            //    Gender= memberss.Gender.ToString(),
            //    DateOfBirth= memberss.DateOfBrith.ToString(),
            //    Address =$"{ memberss.Address.BuildingNumber}-{memberss.Address.Street}-{memberss.Address.City}"

            //};
        }

        async Task<IEnumerable<ViewMember>> IMemberServic.GetMemberasncy(CancellationToken ct=default)
        {
            var members = await _memberRepository.GetAllMemberAsync(ct);
            //var viewmembers = members.Select(R => new ViewMember
            //{
            //    Id = R.Id,
            //    Name = R.Name,
            //    Email = R.Email,
            //    Phone = R.Phone,
            //    photo = R.photo,
            //    Gender = R.Gender.ToString()
            //});
           var viewmembers = _mapper.Map<IEnumerable<ViewMember>>(members);

            return viewmembers;
        }

        public async Task<EditViewModel> GetMember(int id, CancellationToken ct=default)
        {
         var result =  await _memberRepository.FristOrDefaultAsync(m => m.Id == id , ct:ct);

            if (result is null) return null;

           var member= _mapper.Map<EditViewModel>(result);

            //var member = new EditViewModel()
            //{
            //    Name = result.Name,
            //    Email = result.Email,
            //    Phone = result.Phone,
            //    BuildingNumber = result.Address.BuildingNumber,
            //    City = result.Address.City,
            //    Street = result.Address.Street
            //};

            return member;



        }

        public async Task<bool> UpDateMember(int id, EditViewModel editView, CancellationToken ct) 
        {
            var Results = await _memberRepository.FristOrDefaultAsync(M=>M.Id== id,true,ct);

            if (Results is null) return false;

            if(await _memberRepository.AnyAsync(M=>M.Email== editView.Email && M.Id!=id, ct )) return false;
            if(await _memberRepository.AnyAsync(M=>M.Phone== editView.Phone && M.Id!=id,ct )) return false;

            Results.Name = editView.Name;
            Results.Email = editView.Email;
            Results.Phone = editView.Phone;
            Results.Address.BuildingNumber = editView.BuildingNumber;
            Results.Address.City = editView.City;
            Results.Address.Street = editView.Street;

            _mapper.Map(editView, Results);


            return await _memberRepository.GetUpdateAsync(ct)>0;


        }

          public async Task<bool> DeleteMember(int id, CancellationToken ct)
        {
           var member= await _memberRepository.FristOrDefaultAsync(M => M.Id == id,true,ct);
            if(member is null) return false;

            var flag=await _memberShipRepository.AnyAsync(m => m.Id== id && m.EndDate>DateTime.Now,ct);
            if(flag)return false;

          
           
              var result =  await _memberRepository.GetDeleteAsync(member, ct)>0;
            if(result&& member.photo is not null)
            {
                _attachmentService.Delete(member.photo, "MembersPictures");
            }
            return result;


        }

        public async Task<string?> GetMemberPhotoAsync(int MemberId, CancellationToken ct = default)
        {
            return await _memberRepository.GetPhotoAsync(MemberId, ct);
        }
    }
}

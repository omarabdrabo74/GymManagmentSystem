using AutoMapper;
using MVC05.Enteties;
using MVC05.Repositories.Interfaces;
using MVC05.Services.Interfaces;
using MVC05.ViewModels.Members;
using MVC06.Services.Interfaces;

namespace MVC05.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IMemberRepository memberRepository, IMemberShipRepository memberShipRepository,IMapper mapper,IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            //validation
            if(await _memberRepository.AnyAsync(m=>m.Email == createMember.Email)) return false;
            if(await _memberRepository.AnyAsync(m=>m.Phone == createMember.Phone)) return false;
            //logic update file -->return photo name 
          using var stream=  createMember.PhotoFile.OpenReadStream();
        var photo= await   _attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MembersPictures", ct);
            //mapping
            var member = _mapper.Map<Member>(createMember);
            member.Photo= photo;
           var result= await _memberRepository.AddAsync(member) > 0;
            if(result==false)
            {
              _attachmentService.Delete(member.Photo, "MembersPictures");
            }
            return result;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            if(member == null)  return false;

            var flag = await _memberShipRepository.AnyAsync(m => m.Id == id && m.EndDate > DateTime.Now,ct);
            if(flag) return false;

          var result =await _memberRepository.DeleteAsync(member)>0;
            if(result==true&&member.Photo is not null)
            {
                _attachmentService.Delete(member.Photo, "MembersPictures");
            }
            return result;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members=await _memberRepository.GetAllAsync(ct);
            //mapping
         
             var memberViewModels=_mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberViewModels;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberid, CancellationToken ct = default)
        {
        return await    _memberRepository.GetPhotoAsync(memberid, ct);
        }

        public async Task<MemberDetailsViewModel?> GetMembersDetailsAsync(int id, CancellationToken ct = default)
        {
          var member=await _memberRepository.GetMemberWithCuurentOrUpComingMemberShipAsync(id,DateTime.Now,ct);
            if(member==null)return null;
         
            var memberviewmodel=_mapper.Map<MemberDetailsViewModel>(member);
            return memberviewmodel;

        }

        public async Task<UpdateMemberViewModel?> GetMemebrToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member=await _memberRepository.FirstOrDefaultAsync(m=> m.Id == id,ct:ct);
            if (member == null) return null;
            //mapping
            var MemberViewModel = _mapper.Map<UpdateMemberViewModel>(member);
            return MemberViewModel;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
          var member=await _memberRepository.FirstOrDefaultAsync(m=>m.Id==id,true,ct:ct);
            if(member == null) return false;
            if(await _memberRepository.AnyAsync(m=>m.Email== updateMember.Email&&m.Id!=id,ct:ct)) return false;
            if(await _memberRepository.AnyAsync(m=>m.Phone== updateMember.Phone&&m.Id!=id,ct:ct)) return false;
            //update
         
            _mapper.Map(updateMember, member);
            return await _memberRepository.UpdateAsync(member, ct)  > 0;
        }
    }
}

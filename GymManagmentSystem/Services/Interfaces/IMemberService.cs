using MVC05.ViewModels.Members;

namespace MVC05.Services.Interfaces
{
    public interface IMemberService
    {
      Task<IEnumerable<MemberViewModel>>  GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMembersDetailsAsync(int id , CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemebrToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id,  CancellationToken ct = default);
        Task<string?> GetMemberPhotoAsync(int memberid, CancellationToken ct = default);
    }
}

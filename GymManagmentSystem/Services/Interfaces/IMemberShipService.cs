using MVC05.ViewModels.MemberShips;
using MVC06.ViewModels.MemberShips;

namespace MVC05.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipsViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool>CreateMemberShipAsync(CreateMemberShipViewModel createMemberShip, CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int membershipid, CancellationToken ct = default);
    }
}

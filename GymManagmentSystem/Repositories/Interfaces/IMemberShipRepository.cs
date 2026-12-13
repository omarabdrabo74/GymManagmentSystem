using MVC05.Enteties;
using MVC06.ViewModels.MemberShips;
using System.Linq.Expressions;

namespace MVC05.Repositories.Interfaces
{
    public interface IMemberShipRepository:IGenericRepository<MemberShip>
    {
        
        Task<IEnumerable<MemberShip>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip,bool>>?predicate=null,CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberid,DateTime now,CancellationToken ct=default);
    }

}

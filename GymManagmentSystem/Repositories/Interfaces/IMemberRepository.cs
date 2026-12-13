using MVC05.Enteties;
using System.Linq.Expressions;

namespace MVC05.Repositories.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {
     Task<Member?> GetMemberWithCuurentOrUpComingMemberShipAsync(int memberId,DateTime now,CancellationToken ct=default);
Task<string?>GetPhotoAsync(int memberId,CancellationToken ct=default);
    }
}

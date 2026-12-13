using MVC05.Enteties;
using MVC05.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC06.Repositories.Interfaces
{
    public interface ISessionRepository:IGenericRepository<Session>
    {
        // Index: all sessions + trainer (Include)
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default);

        // Details / Delete: one session + trainer (Include)
        Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken ct = default);

        // "A trainer can't run two sessions at the same time"
        Task<bool> HasOverlappingSessionAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId = null, CancellationToken ct = default);
    }
}

using MVC05.Enteties;

namespace MVC05.Repositories.Interfaces
{
    public interface ITrainerRepository:IGenericRepository<Trainer>
    {
        // Any session (past, ongoing or upcoming) for this trainer?
        public  Task<bool> HasSessionsAsync(int id, CancellationToken ct = default);
    }
}

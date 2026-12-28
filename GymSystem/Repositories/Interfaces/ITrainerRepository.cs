using GymSystem.Entities;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetTrainerWithFutureSessionsAsync(int id, DateTime now, CancellationToken ct = default);
        Task<int> AddAsync(Trainer entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);

    }
}

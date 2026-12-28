using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContexts _dbContext;

        public TrainerRepository(GymDbContexts dbcontext)
        {
            _dbContext = dbcontext;
        }

        public Task<int> AddAsync(Trainer entity, CancellationToken ct = default)
        {
            _dbContext.Trainers.Add(entity);
            return SaveAsync(ct);
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking().ToListAsync(cancellationToken: ct);
        }

        public Task<Trainer?> GetTrainerWithFutureSessionsAsync(int id, DateTime now, CancellationToken ct = default)
    => _dbContext.Trainers
        .AsNoTracking()
        .Include(t => t.Sessions.Where(s => s.StartDate >= now))
        .FirstOrDefaultAsync(t => t.Id == id, ct);



        public Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
    => _dbContext.Trainers.AsNoTracking().AnyAsync(predicate, ct);
        #region Helper Methods
        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);

            }

            catch (DbUpdateException ex)
            {
                return 0;
            }

        }
        #endregion
    }
}
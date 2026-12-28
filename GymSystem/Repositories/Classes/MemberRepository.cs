using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContexts _dbContext;

        public MemberRepository(GymDbContexts dbcontext)
        {
            _dbContext = dbcontext;
        }

        public Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
            _dbContext.Members.Add(entity);
            return SaveAsync(ct);
        }

        public Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        => _dbContext.Members.AsNoTracking().AnyAsync(predicate, ct);

        public async Task<int> DeleteAsync(Member entity, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = tracking ? _dbContext.Members : _dbContext.Members.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(cancellationToken: ct);
        }

        public  async Task<Member?> GetMemberWithCurrentOrUpComingMembershipsAsync(int id, DateTime now, CancellationToken ct = default)
        => await _dbContext.Members.AsNoTracking()
            .Include(m => m.MemberSubscriptions
            .Where(mp =>mp.EndDate >= now)
            .OrderBy(mp=>mp.StartDate)
            .Take(1))
            .ThenInclude(mp => mp.Plan)
            .FirstOrDefaultAsync(m => m.Id == id,ct);

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }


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

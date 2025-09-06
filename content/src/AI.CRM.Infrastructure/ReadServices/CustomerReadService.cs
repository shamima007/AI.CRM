using AI.CRM.Application.Member.Shared;
using AI.CRM.Infrastructure.Exceptions;
using AI.CRM.Infrastructure.Persistance.MsSql;
using Microsoft.EntityFrameworkCore;

namespace AI.CRM.Infrastructure
{

    public class MemberReadService : Application.Shared.IMemberReadService
    {
        private readonly AppDbContext _dbContext;

        public MemberReadService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IQueryable<T> ExecuteSqlQueryAsync<T>(string sql, object[] parameters, CancellationToken cancellationToken) where T : class
        {
            return _dbContext.Set<T>()
                .FromSqlRaw(sql, parameters)
                .AsNoTracking();
        }

        public async Task<MemberDto> GetMemberById(Guid MemberId, CancellationToken cancellationToken)
        {
            var Member = await _dbContext.Members
                .TagWithCallSite()
                .AsSplitQuery()
                .Where(o => (Guid)o.MemberId == MemberId)
                .FirstOrDefaultAsync(cancellationToken);

            if (Member is null)
            {
                throw new NotFoundException(MemberId);
            }

            return Member.ToDto();
        }

    }
}

using AI.CRM.Domain.Members;
using AI.CRM.Infrastructure.Exceptions;
using AI.CRM.Infrastructure.Persistance.MsSql;
using Microsoft.EntityFrameworkCore;

namespace AI.CRM.Infrastructure.Persistance.Configuration.Domain.Members
{
    public class MemberRepository : IMemberRepository
    {
        private readonly AppDbContext _appDbContext;

        public MemberRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task AddAsync(Member Member, CancellationToken cancellationToken = default)
            => await _appDbContext.AddAsync(Member, cancellationToken);

        public async Task<Member?> GetAsync(Guid MemberId, CancellationToken cancellationToken = default)
        {
            var Member = await _appDbContext
            .Members
            .Where(x => ((Guid)x.MemberId) == MemberId)
            .SingleOrDefaultAsync(cancellationToken);

            if (Member is null)
            {
                throw new NotFoundException(MemberId);
            }

            return Member;
        }
    }
}

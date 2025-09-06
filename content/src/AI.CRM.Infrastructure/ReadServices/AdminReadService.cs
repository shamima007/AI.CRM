using AI.CRM.Application.Order.BrowseMembers;
using AI.CRM.Application.Shared;
using AI.CRM.Infrastructure.Persistance.MsSql;
using Microsoft.EntityFrameworkCore;

namespace AI.CRM.Infrastructure
{

    public class AdminReadService : Application.Shared.IAdminReadService
    {
        private readonly AppDbContext _dbContext;

        public AdminReadService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BrowseMembersDto> BrowseMembers(PaginationParameters paginationParameters, CancellationToken cancellationToken)
        {

            var query = _dbContext.Members.AsQueryable();

            var totalCount = await query.CountAsync();

            if (string.IsNullOrWhiteSpace(paginationParameters.OrderColumn))
                query.OrderBy(x => x.MemberId);

            var MemberDtos = await query
                .AsNoTracking()
                .TagWithCallSite()
                .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
                .Take(paginationParameters.PageSize)
                .Select(Member => new BrowseMemberDto(
                         Member.MemberId.Value,
                         Member.FullName)
                ).ToListAsync();



            return new BrowseMembersDto(MemberDtos, totalCount);
        }

    }
}

using AI.CRM.Application.Order.BrowseCustomers;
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

        public async Task<BrowseCustomersDto> BrowseCustomers(PaginationParameters paginationParameters, CancellationToken cancellationToken)
        {

            var query = _dbContext.Customers.AsQueryable();

            var totalCount = await query.CountAsync();

            if (string.IsNullOrWhiteSpace(paginationParameters.OrderColumn))
                query.OrderBy(x => x.CustomerId);

            var customerDtos = await query
                .AsNoTracking()
                .TagWithCallSite()
                .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
                .Take(paginationParameters.PageSize)
                .Select(customer => new BrowseCustomerDto(
                         customer.CustomerId.Value,
                         customer.FullName)
                ).ToListAsync();



            return new BrowseCustomersDto(customerDtos, totalCount);
        }

    }
}

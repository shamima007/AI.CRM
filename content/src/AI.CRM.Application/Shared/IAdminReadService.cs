using AI.CRM.Application.Order.BrowseCustomers;

namespace AI.CRM.Application.Shared
{
    public interface IAdminReadService
    {
        Task<BrowseCustomersDto> BrowseCustomers(PaginationParameters paginationParameters, CancellationToken cancellationToken);
    }
}

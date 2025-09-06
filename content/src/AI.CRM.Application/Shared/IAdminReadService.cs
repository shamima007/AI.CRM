using AI.CRM.Application.Order.BrowseMembers;

namespace AI.CRM.Application.Shared
{
    public interface IAdminReadService
    {
        Task<BrowseMembersDto> BrowseMembers(PaginationParameters paginationParameters, CancellationToken cancellationToken);
    }
}

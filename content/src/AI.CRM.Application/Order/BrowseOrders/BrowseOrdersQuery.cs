using AI.CRM.Application.Shared;

namespace AI.CRM.Application.Order.BrowseOrders
{
    public sealed record BrowseOrdersQuery(Guid MemberId, PaginationParameters PaginationParameters);
}

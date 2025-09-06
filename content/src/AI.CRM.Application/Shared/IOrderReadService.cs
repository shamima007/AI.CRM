using AI.CRM.Application.Order.BrowseOrders;
using AI.CRM.Application.Order.GetOrder;

namespace AI.CRM.Application.Shared
{
    public interface IOrderReadService
    {
        IQueryable<T> ExecuteSqlQueryAsync<T>(string sql, object[] parameters, CancellationToken cancellationToken) where T : class;

        Task<BrowseOrdersDto> BrowseOrders(Guid customerId, PaginationParameters paginationParameters, CancellationToken cancellationToken);
        Task<OrderDto> GetOrderById(Guid orderId, CancellationToken cancellationToken);
    }
}

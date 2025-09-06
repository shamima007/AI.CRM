using AI.CRM.Application.Customer.Shared;

namespace AI.CRM.Application.Shared
{
    public interface ICustomerReadService
    {
        IQueryable<T> ExecuteSqlQueryAsync<T>(string sql, object[] parameters, CancellationToken cancellationToken) where T : class;

        Task<CustomerDto> GetCustomerById(Guid customerId, CancellationToken cancellationToken);
    }
}

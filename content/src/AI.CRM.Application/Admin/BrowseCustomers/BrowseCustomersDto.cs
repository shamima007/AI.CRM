using AI.CRM.Application.Order.BrowseOrders;

namespace AI.CRM.Application.Order.BrowseCustomers
{
    public sealed record BrowseCustomersDto(List<BrowseCustomerDto> Customers, int TotalCount);
    public sealed record BrowseCustomerDto(Guid Id, string FullName);

}


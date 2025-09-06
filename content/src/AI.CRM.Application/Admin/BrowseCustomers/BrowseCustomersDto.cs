using AI.CRM.Application.Order.BrowseOrders;

namespace AI.CRM.Application.Order.BrowseMembers
{
    public sealed record BrowseMembersDto(List<BrowseMemberDto> Members, int TotalCount);
    public sealed record BrowseMemberDto(Guid Id, string FullName);

}


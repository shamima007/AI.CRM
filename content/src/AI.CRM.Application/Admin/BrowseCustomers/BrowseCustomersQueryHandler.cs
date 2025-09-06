using AI.CRM.Application.Shared;
using MassTransit;

namespace AI.CRM.Application.Order.BrowseMembers
{
    public class BrowseMembersQueryHandler : IConsumer<BrowseMembersQuery>
    {
        private readonly IAdminReadService _adminReadService;

        public BrowseMembersQueryHandler(IAdminReadService adminReadService)
        {
            _adminReadService = adminReadService;
        }

        public async Task Consume(ConsumeContext<BrowseMembersQuery> query)
        {
            var orders = await _adminReadService.BrowseMembers(
                query.Message.PaginationParameters,
                query.CancellationToken);

            await query.RespondAsync(orders);
        }
    }
}

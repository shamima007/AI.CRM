using AI.CRM.Application.Member.Shared;
using AI.CRM.Application.Shared;
using AI.CRM.Domain.Members.DomainEvents;
using MassTransit;

namespace AI.CRM.Application.Member.ChangeEmail.DomainEventHandlers
{
    public class MemberEmailChangedDomainEventHandler : IConsumer<MemberEmailChangedDomainEvent>
    {
        private readonly ICacheService _cacheService;

        public MemberEmailChangedDomainEventHandler(ICacheService cacheService)
        {
            _cacheService = cacheService;
        }
        public async Task Consume(ConsumeContext<MemberEmailChangedDomainEvent> context)
        {
            //Here, you could send an emails to old and new e-email addresses
            //informing about the correct change of the email address.

            // You could also include other logic here that should be part 
            // of the eventual consistency pattern.

            var MemberDto = await _cacheService.GetAsync<MemberDto>(CacheKeyBuilder.GetMemberKey(context.Message.MemberId), context.CancellationToken);
            if (MemberDto is { })
            {
                await _cacheService.RemoveAsync(CacheKeyBuilder.GetMemberKey(context.Message.MemberId), context.CancellationToken);
            }
        }
    }
}

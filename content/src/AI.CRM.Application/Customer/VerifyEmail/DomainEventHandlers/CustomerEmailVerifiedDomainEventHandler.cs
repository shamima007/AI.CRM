using AI.CRM.Domain.Members.DomainEvents;
using MassTransit;

namespace AI.CRM.Application.Member.VerifyEmail.DomainEventHandlers
{
    public class MemberEmailVerifiedChangedDomainEventHandler : IConsumer<MemberEmailVerifiedDomainEvent>
    {
        public Task Consume(ConsumeContext<MemberEmailVerifiedDomainEvent> context)
        {
            //Here, you could send an email to the Member informing them about the successful verification process.

            // You could also include other logic here that should be part 
            // of the eventual consistency pattern.

            return Task.CompletedTask;
        }
    }
}

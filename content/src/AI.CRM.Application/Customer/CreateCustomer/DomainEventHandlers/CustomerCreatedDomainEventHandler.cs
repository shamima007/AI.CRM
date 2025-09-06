using AI.CRM.Application.Shared;
using AI.CRM.Domain.Members.DomainEvents;
using MassTransit;

namespace AI.CRM.Application.Member.CreateMember.DomainEventHandlers
{
    public class MemberCreatedDomainEventHandler : IConsumer<MemberCreatedDomainEvent>
    {
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateFactory _emailTemplateFactory;

        public MemberCreatedDomainEventHandler(IEmailService emailService, IEmailTemplateFactory emailTemplateFactory)
        {
            _emailService = emailService;
            _emailTemplateFactory = emailTemplateFactory;
        }
        public async Task Consume(ConsumeContext<MemberCreatedDomainEvent> context)
        {
            //We use Mailhog to send email's, to see them please go to: http://localhost:8025

            await SendWelcomeEmail(context.Message);

            // You could also include other logic here that should be part 
            // of the eventual consistency pattern.

        }

        private async Task SendWelcomeEmail(MemberCreatedDomainEvent @event)
        {
            var replacements = new Dictionary<string, string>
            {
                { "FullName", @event.FullName }
            };

            await _emailService.SendWelcomeEmail(@event.Email, replacements);
        }
    }
}

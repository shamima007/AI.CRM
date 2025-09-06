using MassTransit;

namespace AI.CRM.Application.Member.CreateMember
{
    public class MemberCreatedIntegrationEventHandler : IConsumer<MemberCreatedIntegrationEvent>
    {
        public Task Consume(ConsumeContext<MemberCreatedIntegrationEvent> context)
        {
            //This handler is being triggered as a result of mapping MemberCreatedDomainEvent to MemberCreatedIntegrationEvent.
            //Integration events are the way to notify other modules / microservices about changes in our domain.
            //This particular integration event is sent to RabbitMQ by IntegrationEventsProcessor and received here.
            //This handler should never have been placed here; it should be placed in another module or microservice.
            //However, I decided to leave that implementation here just to demonstrate how to register this handler
            //in the IoC container and generally how to use it if needed in the future.

            return Task.CompletedTask;
        }
    }
}

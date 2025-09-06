using AI.CRM.Application.Member.CreateMember;
using AI.CRM.Application.Shared;
using AI.CRM.Domain;
using AI.CRM.Domain.Members.DomainEvents;
using Newtonsoft.Json;

namespace AI.CRM.Infrastructure.Events
{
    public class MemberCreatedEventMapper : IEventMapper
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        public MemberCreatedEventMapper(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }
        public IntegrationEvent Map(IDomainEvent domainEvent)
        {

            var integrationEvent = new IntegrationEvent(
                Guid.NewGuid(),
                _dateTimeProvider.UtcNow,
                typeof(MemberCreatedIntegrationEvent).FullName,
                typeof(MemberCreatedIntegrationEvent).Assembly.GetName().Name,
                JsonConvert.SerializeObject(domainEvent as MemberCreatedDomainEvent, new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.None }));

            return integrationEvent;

        }
    }
}

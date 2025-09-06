using AI.CRM.Application.Customer.CreateCustomer;
using AI.CRM.Application.Shared;
using AI.CRM.Domain;
using AI.CRM.Domain.Customers.DomainEvents;
using Newtonsoft.Json;

namespace AI.CRM.Infrastructure.Events
{
    public class CustomerCreatedEventMapper : IEventMapper
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        public CustomerCreatedEventMapper(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }
        public IntegrationEvent Map(IDomainEvent domainEvent)
        {

            var integrationEvent = new IntegrationEvent(
                Guid.NewGuid(),
                _dateTimeProvider.UtcNow,
                typeof(CustomerCreatedIntegrationEvent).FullName,
                typeof(CustomerCreatedIntegrationEvent).Assembly.GetName().Name,
                JsonConvert.SerializeObject(domainEvent as CustomerCreatedDomainEvent, new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.None }));

            return integrationEvent;

        }
    }
}

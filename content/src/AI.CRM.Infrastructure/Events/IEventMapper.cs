using AI.CRM.Application.Shared;
using AI.CRM.Domain;

namespace AI.CRM.Infrastructure.Events
{
    public interface IEventMapper
    {
        IntegrationEvent Map(IDomainEvent domainEvent);
    }
}

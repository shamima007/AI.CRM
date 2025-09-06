namespace AI.CRM.Infrastructure.Persistance.Configuration.Infrastructure
{
    public sealed record DomainEvent(Guid DomainEventId, DateTime OccuredAt, string Type, string AssemblyName, string Payload, DateTime? ComplatedAt = null);
}

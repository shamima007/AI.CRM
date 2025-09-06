namespace AI.CRM.Domain.Orders.DomainEvents
{
    public sealed record OrderCreatedDomainEvent(Guid OrderId, Guid MemberId) : IDomainEvent;
}

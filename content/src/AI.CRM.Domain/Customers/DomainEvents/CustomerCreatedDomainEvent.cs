namespace AI.CRM.Domain.Customers.DomainEvents
{
    public sealed record CustomerCreatedDomainEvent(Guid CustomerId, string FullName, int Age, string Email) : IDomainEvent;
}

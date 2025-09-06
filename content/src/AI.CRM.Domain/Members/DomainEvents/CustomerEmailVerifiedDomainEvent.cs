namespace AI.CRM.Domain.Members.DomainEvents
{
    public sealed record MemberEmailVerifiedDomainEvent(string NewEmailAddress) : IDomainEvent;
}

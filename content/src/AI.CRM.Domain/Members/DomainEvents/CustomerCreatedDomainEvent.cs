namespace AI.CRM.Domain.Members.DomainEvents
{
    public sealed record MemberCreatedDomainEvent(Guid MemberId, string FullName, int Age, string Email) : IDomainEvent;
}

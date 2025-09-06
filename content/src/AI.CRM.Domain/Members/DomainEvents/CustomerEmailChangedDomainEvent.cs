namespace AI.CRM.Domain.Members.DomainEvents
{
    public sealed record MemberEmailChangedDomainEvent(Guid MemberId, string OldEmailAddress, string NewEmailAddress) : IDomainEvent;
}

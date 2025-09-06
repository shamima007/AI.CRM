using AI.CRM.Domain.Members.Exceptions;

namespace AI.CRM.Domain.Members
{
    public sealed record MemberId(Guid Value)
    {
        public static implicit operator Guid(MemberId id) => id.Value;

        public static implicit operator MemberId(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new InvalidMemberIdDomainException(id);
            }
            return new MemberId(id);
        }
    }
}

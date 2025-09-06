namespace AI.CRM.Domain.Members.Exceptions
{
    public class InvalidMemberAgeDomainException : DomainException
    {
        public InvalidMemberAgeDomainException()
            : base("Member has to be at least 18 years old.")
        {
        }
    }
}

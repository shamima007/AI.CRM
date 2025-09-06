namespace AI.CRM.Domain.Members.Exceptions
{
    public class InvalidMemberIdDomainException : DomainException
    {
        public InvalidMemberIdDomainException(Guid id)
            : base($"The provided GUID '{id}' is not a valid Member ID.")
        {

        }
    }
}

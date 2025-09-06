namespace AI.CRM.Domain.Members.Exceptions
{
    public class InvalidEmailDomainException : DomainException
    {
        public InvalidEmailDomainException(string email)
            : base($"The email address '{email}' is not valid.")
        {
        }
    }
}

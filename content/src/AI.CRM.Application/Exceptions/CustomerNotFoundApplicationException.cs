namespace AI.CRM.Application.Exceptions
{
    public class MemberNotFoundApplicationException : ApplicationException
    {
        public MemberNotFoundApplicationException(Guid id)
            : base($"Member of id: '{id}' has not been found")
        {
        }
    }
}

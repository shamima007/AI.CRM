using AI.CRM.Domain.Customers.Exceptions;
using AI.CRM.Domain.Orders;

namespace AI.CRM.Domain.Customers
{
    public sealed record FullName
    {
        public string Value { get; init; }
        public FullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName) || fullName.Length < CustomerConstants.Customer.FullNameMinLength || fullName.Length > CustomerConstants.Customer.FullNameMaxLength)
            {
                throw new InvalidFullNameDomainException(fullName);
            }
            Value = fullName;
        }
        public static implicit operator string(FullName fullName) => fullName.Value;
        public static implicit operator FullName(string value) => new FullName(value);
    }
}

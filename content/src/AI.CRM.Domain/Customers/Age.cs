using AI.CRM.Domain.Customers.Exceptions;
using AI.CRM.Domain.Orders;

namespace AI.CRM.Domain.Customers
{
    public sealed record Age
    {
        public int Value { get; }
        public DateTime BirthDate { get; }
        public Age(DateTime dateOfBirth)
        {
            BirthDate = DateTime.SpecifyKind(dateOfBirth, DateTimeKind.Utc);
            Value = CalculateAge(dateOfBirth, DateTime.UtcNow);
        }

        private static int CalculateAge(DateTime birthDate, DateTime currentDate)
        {
            var age = currentDate.Year - birthDate.Year;
            if (birthDate.Date > currentDate.AddYears(-age)) age--;
            if (age < CustomerConstants.Customer.MinAllowedAge)
            {
                throw new InvalidCustomerAgeDomainException();
            }
            return age;
        }
    }
}

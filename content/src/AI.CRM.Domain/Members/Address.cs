
using AI.CRM.Domain.Orders;
using AI.CRM.Domain.Members.Exceptions;

namespace AI.CRM.Domain.Members
{
    public sealed record Address
    {
        public string Street { get; private set; }
        public string HouseNumber { get; private set; }
        public string FlatNumber { get; private set; }
        public string Country { get; private set; }
        public string PostalCode { get; private set; }

        public Address(string street, string houseNumber, string flatNumber, string country, string postalCode)
        {
            if (string.IsNullOrWhiteSpace(street) || street.Length > MemberConstants.Member.StreetMaxLength)
                throw new InvalidAddressDomainException(nameof(street));
            if (string.IsNullOrWhiteSpace(postalCode) || postalCode.Length > MemberConstants.Member.PostalCodeMaxLength)
                throw new InvalidAddressDomainException(nameof(postalCode));

            Street = street;
            HouseNumber = houseNumber;
            FlatNumber = flatNumber;
            Country = country;
            PostalCode = postalCode;
        }
    }
}

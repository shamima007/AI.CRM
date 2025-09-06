using AI.CRM.Domain.Orders;
using FluentValidation;

namespace AI.CRM.Application.Member.CreateMember
{
    public class CreateMemberCommandValidator : AbstractValidator<CreateMemberCommand>, IValidator
    {
        public CreateMemberCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().MaximumLength(MemberConstants.Member.EmailMaxLength);
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(MemberConstants.Member.FullNameMaxLength).MinimumLength(MemberConstants.Member.FullNameMinLength);
            RuleFor(x => x.Street).NotEmpty().MaximumLength(MemberConstants.Member.StreetMaxLength);
            RuleFor(x => x.HouseNumber).NotEmpty().MaximumLength(MemberConstants.Member.HouseNumberMaxLength);
            RuleFor(x => x.FlatNumber).NotEmpty().MaximumLength(MemberConstants.Member.FlatNumberMaxLength);
            RuleFor(x => x.Country).NotEmpty().MaximumLength(MemberConstants.Member.CountryMaxLength);
            RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(MemberConstants.Member.PostalCodeMaxLength);
        }
    }
}

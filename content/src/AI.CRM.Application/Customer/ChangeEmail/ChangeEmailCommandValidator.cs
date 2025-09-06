using AI.CRM.Domain.Orders;
using FluentValidation;

namespace AI.CRM.Application.Member.ChangeEmail
{
    public class ChangeEmailCommandValidator : AbstractValidator<ChangeEmailCommand>, IValidator
    {
        public ChangeEmailCommandValidator()
        {
            RuleFor(x => x.MemberId).NotEmpty();
            RuleFor(x => x.NewEmail).NotEmpty().MaximumLength(MemberConstants.Member.EmailMaxLength);
        }
    }
}

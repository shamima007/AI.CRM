using FluentValidation;

namespace AI.CRM.Application.Member.VerifyEmail
{
    public class VerifyEmailCommandValidator : AbstractValidator<VerifyEmailCommand>, IValidator
    {
        public VerifyEmailCommandValidator()
        {
            RuleFor(x => x.MemberId).NotEmpty();
        }
    }
}

using FluentValidation;

namespace AI.CRM.Application.Member.GetMember
{
    public class GetMemberQueryValidator : AbstractValidator<GetMemberQuery>, IValidator
    {
        public GetMemberQueryValidator()
        {
            RuleFor(x => x.MemberId).NotEmpty();
        }
    }
}

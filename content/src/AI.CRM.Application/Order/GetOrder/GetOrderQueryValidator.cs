using FluentValidation;

namespace AI.CRM.Application.Order.GetOrder
{
    public class GetOrderQueryValidator : AbstractValidator<GetOrderQuery>, IValidator
    {
        public GetOrderQueryValidator()
        {
            RuleFor(x => x.OrderId).NotEmpty();
        }
    }
}

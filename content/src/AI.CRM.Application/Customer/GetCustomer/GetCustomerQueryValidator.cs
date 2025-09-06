using FluentValidation;

namespace AI.CRM.Application.Customer.GetCustomer
{
    public class GetCustomerQueryValidator : AbstractValidator<GetCustomerQuery>, IValidator
    {
        public GetCustomerQueryValidator()
        {
            RuleFor(x => x.CustomerId).NotEmpty();
        }
    }
}

namespace AI.CRM.Application.Customer.ChangeEmail
{
    public sealed record ChangeEmailCommand(Guid CustomerId, string NewEmail);
}

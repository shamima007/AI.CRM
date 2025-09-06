namespace AI.CRM.Domain.Orders
{
    public sealed record Money(decimal Amount, string Currency = "USD");
}

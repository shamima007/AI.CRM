namespace AI.CRM.Application.Member.ChangeEmail
{
    public sealed record ChangeEmailCommand(Guid MemberId, string NewEmail);
}

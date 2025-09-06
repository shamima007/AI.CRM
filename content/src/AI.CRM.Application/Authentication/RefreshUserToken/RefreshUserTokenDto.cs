namespace AI.CRM.Application.Authentication.ReLoginMember
{
    public sealed record RefreshUserTokenDto(string AccessToken, string RefreshToken);
}

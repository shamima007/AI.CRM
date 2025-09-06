namespace AI.CRM.Application.Authentication.ReLoginCustomer
{
    public sealed record RefreshUserTokenDto(string AccessToken, string RefreshToken);
}

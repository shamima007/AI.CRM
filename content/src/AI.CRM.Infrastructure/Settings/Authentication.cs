namespace AI.CRM.Infrastructure.Settings
{
    public record Authentication(string Authority, string Audience, string ClientId, string MetadataUrl, string TokenEndpoint);

}

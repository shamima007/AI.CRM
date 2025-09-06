namespace AI.CRM.Infrastructure.Shared
{
    public static class CacheKeyBuilder
    {
        public static string GetMemberKey(Guid MemberId) => $"Member:{MemberId}";
    }
}

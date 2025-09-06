namespace AI.CRM.Application.Shared
{
    public static class CacheKeyBuilder
    {
        public static string GetMemberKey(Guid id) => $"Member:{id}";
        public static string GetOrderKey(Guid id) => $"order:{id}";
    }
}

using AI.CRM.Application.Member.Shared;

namespace AI.CRM.Application.Shared
{
    public interface IMemberReadService
    {
        IQueryable<T> ExecuteSqlQueryAsync<T>(string sql, object[] parameters, CancellationToken cancellationToken) where T : class;

        Task<MemberDto> GetMemberById(Guid MemberId, CancellationToken cancellationToken);
    }
}

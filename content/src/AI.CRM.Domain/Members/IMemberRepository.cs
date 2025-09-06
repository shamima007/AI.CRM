namespace AI.CRM.Domain.Members
{
    public interface IMemberRepository
    {
        Task AddAsync(Member Member, CancellationToken cancellationToken = default);
        Task<Member?> GetAsync(Guid MemberId, CancellationToken cancellationToken = default);
    }
}

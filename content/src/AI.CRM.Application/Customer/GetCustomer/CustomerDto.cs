namespace AI.CRM.Application.Member.Shared
{
    public sealed record MemberDto(Guid MemberId, string FullName, int Age, string Email);

    public static class MemberMapper
    {
        public static MemberDto ToDto(this AI.CRM.Domain.Members.Member Member)
        {
            return new MemberDto(Member.MemberId.Value, Member.FullName.Value, Member.Age.Value, Member.Email.Value);
        }
    }
}

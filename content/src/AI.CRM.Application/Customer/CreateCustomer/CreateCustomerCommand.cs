namespace AI.CRM.Application.Member.CreateMember
{
    public sealed record CreateMemberCommand(string FullName, DateTime BirthDate, string Email, string Street, string HouseNumber, string FlatNumber, string Country, string PostalCode);
}

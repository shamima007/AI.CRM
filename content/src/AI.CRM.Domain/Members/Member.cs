using AI.CRM.Domain.Members.DomainEvents;

namespace AI.CRM.Domain.Members
{
    public class Member : Entity
    {
        public MemberId MemberId { get; private set; }
        public FullName FullName { get; private set; }
        public Age Age { get; private set; }
        public Email Email { get; private set; }
        public bool IsEmailVerified { get; private set; }
        public Address Address { get; private set; }

        private Member() { }

        private Member(MemberId MemberId, FullName fullName, Age age, Email email, Address address)
        {
            MemberId = MemberId;
            FullName = fullName;
            Age = age;
            Email = email;
            IsEmailVerified = false;
            AddDomainEvent(new MemberCreatedDomainEvent(this.MemberId.Value, this.FullName, this.Age.Value, this.Email.Value));
            Address = address;
        }

        public static Member CreateMember(MemberId MemberId, FullName fullName, Age age, Email email, Address address)
        {
            return new Member(MemberId, fullName, age, email, address);
        }

        public void ChangeEmail(Email email)
        {
            if (Email != email)
            {
                Email = email;
                AddDomainEvent(new MemberEmailChangedDomainEvent(this.MemberId, email.Value, Email.Value));
            }
        }

        public void VerifyEmailAddress()
        {
            if (IsEmailVerified == false)
            {
                IsEmailVerified = true;
            }

            AddDomainEvent(new MemberEmailVerifiedDomainEvent(Email.Value));
        }

    }
}

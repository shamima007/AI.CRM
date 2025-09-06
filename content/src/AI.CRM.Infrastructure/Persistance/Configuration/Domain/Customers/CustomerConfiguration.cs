using AI.CRM.Domain.Members;
using AI.CRM.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AI.CRM.Infrastructure.Persistance.Configuration.Domain.Members
{
    internal class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.HasKey(x => x.MemberId);
            builder.Property(x => x.MemberId).HasConversion(x => x.Value, v => new MemberId(v));
            builder.Property(x => x.FullName).HasMaxLength(MemberConstants.Member.FullNameMaxLength);
            builder.Property(x => x.FullName).HasConversion(x => x.Value, v => new FullName(v));
            builder.Property(x => x.Age)
                .HasConversion(
                    age => age.BirthDate,
                    birthDate => new Age(DateTime.SpecifyKind(birthDate, DateTimeKind.Utc))
                )
                .HasColumnType("timestamp with time zone");
            builder.Property(x => x.Email).HasMaxLength(MemberConstants.Member.EmailMaxLength).HasConversion(x => x.Value, v => new Email(v));
            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.IsEmailVerified);
            builder.OwnsOne(x => x.Address, address =>
            {
                address.Property(x => x.Street).HasMaxLength(MemberConstants.Member.StreetMaxLength);
                address.Property(x => x.HouseNumber).HasMaxLength(MemberConstants.Member.HouseNumberMaxLength);
                address.Property(x => x.FlatNumber).HasMaxLength(MemberConstants.Member.FlatNumberMaxLength);
                address.Property(x => x.Country).HasMaxLength(MemberConstants.Member.CountryMaxLength);
                address.Property(x => x.PostalCode).HasMaxLength(MemberConstants.Member.PostalCodeMaxLength);
            });
            builder.Property<byte[]>("Version").IsRowVersion();
        }
    }
}

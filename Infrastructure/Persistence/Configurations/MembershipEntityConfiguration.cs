using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.ToTable("Memberships");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired();
        builder.Property(x => x.MembershipType)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(x => x.Price)
            .HasColumnType("decimal(18,2)");
        builder.Property(x => x.Created)
            .IsRequired();
        builder.Property(x => x.IsActive)
            .IsRequired();
    }
}

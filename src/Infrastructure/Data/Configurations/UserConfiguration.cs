using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vyneora.Domain.Entities;
using Vyneora.Infrastructure.Identity;

namespace Vyneora.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("UserProfiles");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Pseudo)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.ImageUrl)
            .HasMaxLength(2048);

        builder.Property(u => u.Bio)
            .HasMaxLength(500);

        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(u => u.IdentityUserId)
            .IsRequired();

        // Unique pseudo
        builder.HasIndex(u => u.Pseudo)
            .IsUnique();

        // Relationship with ASP.NET Core Identity
        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<User>(u => u.IdentityUserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

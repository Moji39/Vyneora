using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vyneora.Domain.Entities;

namespace Vyneora.Infrastructure.Data.Configurations;

public class FollowConfiguration : IEntityTypeConfiguration<Follow>
{
    public void Configure(EntityTypeBuilder<Follow> builder)
    {
        builder.ToTable("Follows");

        builder.HasKey(f => f.Id);

        builder.HasOne(f => f.Follower)
            .WithMany(u => u.Following)
            .HasForeignKey(f => f.FollowerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(f => f.Following)
            .WithMany(u => u.Followers)
            .HasForeignKey(f => f.FollowingId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(f => new
        {
            f.FollowerId,
            f.FollowingId
        }).IsUnique();

        builder.HasIndex(f => f.FollowingId);

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Follow_NoSelfFollow",
            "[FollowerId] <> [FollowingId]"
        ));
    }
}

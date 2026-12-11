using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vyneora.Domain.Entities;

namespace Vyneora.Infrastructure.Data.Configurations;

public class ReactionConfiguration : IEntityTypeConfiguration<Reaction>
{
    public void Configure(EntityTypeBuilder<Reaction> builder)
    {
        builder.ToTable("Reactions");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.HasOne(r => r.User)
            .WithMany(u => u.Reactions)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(r => r.Post)
            .WithMany(p => p.Reactions)
            .HasForeignKey(r => r.PostId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(r => r.Comment)
            .WithMany(c => c.Reactions)
            .HasForeignKey(r => r.CommentId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(r => new { r.UserId, r.PostId })
            .IsUnique()
            .HasFilter("[PostId] IS NOT NULL");

        builder.HasIndex(r => new { r.UserId, r.CommentId })
            .IsUnique()
            .HasFilter("[CommentId] IS NOT NULL");

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Reaction_Target",
            "([PostId] IS NOT NULL AND [CommentId] IS NULL) OR " +
            "([PostId] IS NULL AND [CommentId] IS NOT NULL)"
        ));
    }
}

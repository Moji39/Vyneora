using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vyneora.Domain.Entities;

namespace Vyneora.Infrastructure.Data.Configurations;

public class PostMediaConfiguration : IEntityTypeConfiguration<PostMedia>
{
    public void Configure(EntityTypeBuilder<PostMedia> builder)
    {
        builder.ToTable("PostMedias");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Url)
            .IsRequired()
            .HasMaxLength(2048);

        builder.Property(m => m.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(m => m.Position)
            .IsRequired();

        builder.HasOne(m => m.Post)
            .WithMany(p => p.Medias)
            .HasForeignKey(m => m.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => new { m.PostId, m.Position })
            .IsUnique();

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_PostMedia_Position",
            "[Position] >= 0"
        ));
    }
}

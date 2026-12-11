using Vyneora.Domain.Entities;

namespace Vyneora.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> UserProfiles { get; }

    DbSet<Post> Posts { get; }

    DbSet<PostMedia> PostMedias { get; }

    DbSet<Comment> Comments { get; }

    DbSet<Reaction> Reactions { get; }

    DbSet<Follow> Follows { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}

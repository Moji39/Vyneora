namespace Vyneora.Domain.Entities;

public class Post : BaseAuditableEntity
{
    public string? Caption { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public ICollection<PostMedia> Medias { get; set; } = new List<PostMedia>();

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();
}

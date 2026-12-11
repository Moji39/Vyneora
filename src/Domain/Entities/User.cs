namespace Vyneora.Domain.Entities;

public class User : BaseAuditableEntity
{
    public string IdentityUserId { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Pseudo { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public string? Bio { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Post> Posts { get; set; } = new List<Post>();

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();

    public ICollection<Follow> Followers { get; set; } = new List<Follow>();

    public ICollection<Follow> Following { get; set; } = new List<Follow>();
}

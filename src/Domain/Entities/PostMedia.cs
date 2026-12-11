using Vyneora.Domain.Enums;

namespace Vyneora.Domain.Entities;

public class PostMedia : BaseAuditableEntity
{
	public string Url { get; set; } = null!;

    public MediaType Type { get; set; }

    public int Position { get; set; }

    public int PostId { get; set; }

    public Post Post { get; set; } = null!;
}

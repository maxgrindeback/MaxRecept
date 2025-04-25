namespace MaxRecept.Domain.DTOs;

public class CommentDto
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string? UserId { get; set; }
    public int? ParentId { get; set; }
    public bool IsDeleted { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public List<CommentDto> Replies { get; set; } = [];
    public string? IpAddress { get; set; }
}
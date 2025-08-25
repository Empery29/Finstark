namespace Finstark.Api.Dtos.Comment
{
    public class CommentDto
    {
        public int Id { get; set; }
        public string Tittle { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

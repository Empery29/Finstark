namespace Finstark.Api.Dtos.Comment
{
    public class CreateCommentRequestModel
    {
        public string Tittle { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

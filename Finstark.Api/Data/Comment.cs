namespace Finstark.Api.Data
{
    public class Comment
    {
        public int Id { get; set; }
        public string Tittle { get; set; } 
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
       
        public int StockId { get; set; }
        public Stock Stock { get; set; } = null!;
        
    }
}

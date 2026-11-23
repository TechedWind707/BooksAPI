namespace BooksAPI.DTOs
{
    public class BookReview
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Rating { get; set; }
        public bool IsPublished { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public User User { get; set; } = null!;
    }
}

namespace BooksAPI.DTOs
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;
        public int YearPublished { get; set; }
        public int AudienceCategoryId { get; set; }
        public AudienceCategory AudienceCategory { get; set; } = null!;
        public string? UploadedCoverUrl { get; set; }
        public string? Isbn { get; set; }
        public string? CoverImageUrl { get; set; }
        public List<BookReview> Reviews { get; set; } = null!;
    }
}

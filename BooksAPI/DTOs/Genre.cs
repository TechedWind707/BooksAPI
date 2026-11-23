using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BooksAPI.DTOs
{
    public class Genre
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
    }
}

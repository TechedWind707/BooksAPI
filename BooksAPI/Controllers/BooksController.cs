using BooksAPI.DTOs;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace BooksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IDbConnection _db;

        // Constructor
        public BooksController(IDbConnection db)
        {
            _db = db;
        }

        // GET api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAllBooks()
        {
            var sql = @"SELECT b.*, g.*, ac.*
                        FROM Book b
                        INNER JOIN Genre g ON b.GenreId = g.Id
                        INNER JOIN AudienceCategory ac ON b.AudienceCategoryId = ac.Id";

            var books = await _db.QueryAsync<Book, Genre, AudienceCategory, Book>(sql,
                (b, g, ac) =>
                {
                    b.Genre = g;
                    b.AudienceCategory = ac;
                    b.Reviews = new List<BookReview>();
                    return b;
                },
                splitOn: "Id,Id");

            return Ok(books);
        }

        // GET api/books/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            var sql = @"SELECT  b.*, c.*, g.*, br.*, u.*
                        FROM Book b
                        INNER JOIN AudienceCategory c ON b.AudienceCategoryId = c.Id
                        INNER JOIN Genre g ON b.GenreId = g.Id
                        LEFT OUTER JOIN BookReview br ON b.Id = br.BookId
                        INNER JOIN UserSnapshot u ON u.UserId = br.CreatedBy
                        WHERE b.Id = @Id";

            //Create a null Book object to hold the result
            Book? book = null;

            await  _db.QueryAsync<Book, AudienceCategory, Genre, BookReview, User, Book>(sql,
                (b, c, g, br, u) =>
                {
                    // If the book object is null, create a new instance
                    if (book == null)
                    {
                        book = b;
                        book.Genre = g;
                        book.AudienceCategory = c;
                        book.Reviews = new List<BookReview>();
                    }
                    // If the review is not null, add it to the book's reviews
                    if (br != null)
                    {
                        br.User = u;
                        book.Reviews.Add(br);
                    }
                    return book;
                },
                new { Id = id },
                splitOn: "Id,Id,Id,UserId");
            return Ok(book);
        }

    }
}

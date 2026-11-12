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
        public async Task<ActionResult<IEnumerable<Book>>> GetAll()
        {
            var sql = "SELECT * FROM Book";

            var books = await _db.QueryAsync<Book>("SELECT * FROM Book");

            return Ok(books);
        }

    }
}

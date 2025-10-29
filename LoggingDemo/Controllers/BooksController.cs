using LoggingDemo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoggingDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController: ControllerBase
    {
        private static List<Book> Books = new List<Book>()
        {
            new Book () { Id = 1001, Title = "ASP.NET Core", Author = "Pranaya", YearPublished = 2019 },
            new Book(){ Id = 1002, Title = "SQL Server", Author = "Pranaya", YearPublished = 2022 }
        };
        private readonly ILogger<BooksController> _logger;

        public BooksController(ILogger<BooksController> logger)
        {
            _logger = logger;
        }
        [HttpPost("all-logs")]
        public IActionResult AddBook([FromBody] Book book)
        {
            Books.Add(book);

            // Log the newly added book using structured logging.
            // The '@' operator tells Serilog to serialize the object as structured data.
            // {@Book} tells Serilog to capture all properties as structured data
            _logger.LogInformation("Add a new book {@Book}", book);
            return Ok();
        }

        [HttpGet]
        public IActionResult GetBooks()
        {
            // Log the retrieval of books and include the entire collection as structured data.
            // Logs the list of books as structured data
            _logger.LogInformation("Retrieved all books. Books: {@Books}", Books);
            return Ok(Books);
        }
    }
}

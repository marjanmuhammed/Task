using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AdoAPP.Services;
using AdoAPP.Models;

namespace AdoAPP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly BookService _bookservice;

        public BookController(BookService bookService)
        {
            _bookservice = bookService;
        }

        [HttpPost]
        public async Task<ActionResult> AddBook(Book book)
        {
            if (book == null)
            {
                return BadRequest("Book data is null.");
            }
            await _bookservice.AddBook(book);
            return Ok("Book added successfully.");
        }

        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetAllBooks()
        {
            var book = await _bookservice.GetAllBooks();

            if (book == null || !book.Any())
            {
                return NotFound("No Book found.");
            }
            else
            {
                return Ok(book);
            }
        }
        [HttpPut]

        public async Task<ActionResult> UpdateBook(Book book)
        {
            if (book == null || book.BookId <= 0)
            {
                return BadRequest("Invalid book data.");
            }
            await _bookservice.UpdateBook(book);
            return Ok("Book updated successfully.");
        }


        [HttpDelete("{id}")]

        public async Task<ActionResult> DeleteBook(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid Book ID.");
            }
            await _bookservice.DeleteBook(id);
            return Ok("Book deleted successfully.");
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid Book ID.");
            }
            var book = await _bookservice.GetBookById(id);
            if (book == null)
            {
                return NotFound("Book not found.");
            }
            return Ok(book);
        }



    }


}

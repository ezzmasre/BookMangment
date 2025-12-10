// BookMangment/Controllers/BookController.cs
using Microsoft.AspNetCore.Mvc;
using BookMangment.DTOs;
using BookMangment.Services;

namespace BookMangment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase  // Changed from BookAuthorController
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // GET: api/Book
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookResponseDto>>> GetAllBooks()
        {
            try
            {
                var books = await _bookService.GetAllBooksAsync();
                return Ok(books);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/Book/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookResponseDto>> GetBook(int id)
        {
            try
            {
                var book = await _bookService.GetBookByIdAsync(id);

                if (book == null)
                    return NotFound($"Book with ID {id} not found");

                return Ok(book);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: api/Book
        [HttpPost]
        public async Task<ActionResult<BookResponseDto>> CreateBook([FromBody] BookCreateDto createDto)
        {
            try
            {
                if (createDto == null)
                    return BadRequest("Book data is required");

                var createdBook = await _bookService.CreateBookAsync(createDto);

                return CreatedAtAction(nameof(GetBook), new { id = createdBook.Id }, createdBook);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT: api/Book/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] BookUpdateDto updateDto)
        {
            try
            {
                if (updateDto == null)
                    return BadRequest("Book data is required");

                var updatedBook = await _bookService.UpdateBookAsync(id, updateDto);

                if (updatedBook == null)
                    return NotFound($"Book with ID {id} not found");

                return Ok(updatedBook);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // DELETE: api/Book/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            try
            {
                var result = await _bookService.DeleteBookAsync(id);

                if (!result)
                    return NotFound($"Book with ID {id} not found");

                return NoContent(); // 204 No Content
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/Book/search?title=programming
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<BookResponseDto>>> SearchBooks([FromQuery] string title)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(title))
                    return BadRequest("Search term is required");

                var books = await _bookService.SearchBooksByTitleAsync(title);
                return Ok(books);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/Book/publisher/5
        [HttpGet("publisher/{publisherId}")]
        public async Task<ActionResult<IEnumerable<BookResponseDto>>> GetBooksByPublisher(int publisherId)
        {
            try
            {
                var books = await _bookService.GetBooksByPublisherIdAsync(publisherId);
                return Ok(books);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
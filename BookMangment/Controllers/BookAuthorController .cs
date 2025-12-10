// BookMangment/Controllers/BookAuthorController.cs
using Microsoft.AspNetCore.Mvc;
using BookMangment.Repositories;
using BookMangment.DTOs;
using BookMangment.Model;
using BookMangment.Reposotiry;
using BookMangment.Services;

namespace BookMangment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookAuthorController : ControllerBase
    {
        private readonly IBookAuthorRepository _bookAuthorRepository;
        private readonly IBookService _bookRepository;
        private readonly IAuthorRepository _authorRepository;

        public BookAuthorController(
            IBookAuthorRepository bookAuthorRepository,
            IBookService bookRepository,
            IAuthorRepository authorRepository)
        {
            _bookAuthorRepository = bookAuthorRepository;
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
        }

        // GET: api/BookAuthor
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookAuthorResponseDto>>> GetBookAuthors()
        {
            var bookAuthors = await _bookAuthorRepository.GetAllAsync();
            return bookAuthors.Select(ba => new BookAuthorResponseDto
            {
                Id = ba.Id,
                BookId = ba.BookId,
                BookTitle = ba.books?.Title ?? "Unknown",
                AuthorId = ba.AuthorId,
                AuthorName = ba.author?.Name ?? "Unknown"
            }).ToList();
        }

        // GET: api/BookAuthor/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookAuthorResponseDto>> GetBookAuthor(int id)
        {
            var bookAuthor = await _bookAuthorRepository.GetByIdAsync(id);
            if (bookAuthor == null)
                return NotFound($"BookAuthor with ID {id} not found");

            return new BookAuthorResponseDto
            {
                Id = bookAuthor.Id,
                BookId = bookAuthor.BookId,
                BookTitle = bookAuthor.books?.Title ?? "Unknown",
                AuthorId = bookAuthor.AuthorId,
                AuthorName = bookAuthor.author?.Name ?? "Unknown"
            };
        }

        // POST: api/BookAuthor
        [HttpPost]
        public async Task<ActionResult<BookAuthorResponseDto>> CreateBookAuthor(BookAuthorCreateDto createDto)
        {
            // Check if book exists
            var book = await _bookRepository.GetBookByIdAsync(createDto.BookId);
            if (book == null)
                return BadRequest($"Book with ID {createDto.BookId} does not exist");

            // Check if author exists
            var author = await _authorRepository.GetByIdAsync(createDto.AuthorId);
            if (author == null)
                return BadRequest($"Author with ID {createDto.AuthorId} does not exist");

            var bookAuthor = new Book_Author
            {
                BookId = createDto.BookId,
                AuthorId = createDto.AuthorId
            };

            var createdBookAuthor = await _bookAuthorRepository.AddAsync(bookAuthor);

            // Get the created record with includes
            var bookAuthorWithDetails = await _bookAuthorRepository.GetByIdAsync(createdBookAuthor.Id);

            return CreatedAtAction(nameof(GetBookAuthor), new { id = createdBookAuthor.Id }, new BookAuthorResponseDto
            {
                Id = createdBookAuthor.Id,
                BookId = createdBookAuthor.BookId,
                BookTitle = bookAuthorWithDetails?.books?.Title ?? "Unknown",
                AuthorId = createdBookAuthor.AuthorId,
                AuthorName = bookAuthorWithDetails?.author?.Name ?? "Unknown"
            });
        }

        // DELETE: api/BookAuthor/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBookAuthor(int id)
        {
            var result = await _bookAuthorRepository.DeleteAsync(id);
            if (!result)
                return NotFound($"BookAuthor with ID {id} not found");

            return NoContent();
        }

        // DELETE: api/BookAuthor/book/5/author/3
        [HttpDelete("book/{bookId}/author/{authorId}")]
        public async Task<IActionResult> DeleteBookAuthorByBookAndAuthor(int bookId, int authorId)
        {
            var result = await _bookAuthorRepository.DeleteByBookAndAuthorAsync(bookId, authorId);
            if (!result)
                return NotFound($"BookAuthor with BookId {bookId} and AuthorId {authorId} not found");

            return NoContent();
        }

        // GET: api/BookAuthor/book/5/authors
        [HttpGet("book/{bookId}/authors")]
        public async Task<ActionResult<IEnumerable<BookAuthorResponseDto>>> GetAuthorsByBook(int bookId)
        {
            var bookAuthors = await _bookAuthorRepository.GetByBookIdAsync(bookId);
            return bookAuthors.Select(ba => new BookAuthorResponseDto
            {
                Id = ba.Id,
                BookId = ba.BookId,
                BookTitle = ba.books?.Title ?? "Unknown",
                AuthorId = ba.AuthorId,
                AuthorName = ba.author?.Name ?? "Unknown"
            }).ToList();
        }

        // GET: api/BookAuthor/author/3/books
        [HttpGet("author/{authorId}/books")]
        public async Task<ActionResult<IEnumerable<BookAuthorResponseDto>>> GetBooksByAuthor(int authorId)
        {
            var bookAuthors = await _bookAuthorRepository.GetByAuthorIdAsync(authorId);
            return bookAuthors.Select(ba => new BookAuthorResponseDto
            {
                Id = ba.Id,
                BookId = ba.BookId,
                BookTitle = ba.books?.Title ?? "Unknown",
                AuthorId = ba.AuthorId,
                AuthorName = ba.author?.Name ?? "Unknown"
            }).ToList();
        }
    }
}
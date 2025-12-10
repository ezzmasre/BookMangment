// BookMangment/Services/BookService.cs
using BookMangment.Data;
using BookMangment.DTOs;
using BookMangment.Model;
using Microsoft.EntityFrameworkCore;

namespace BookMangment.Services
{
    public class BookService : IBookService
    {
        private readonly DbContextApp _context;

        public BookService(DbContextApp context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BookResponseDto>> GetAllBooksAsync()
        {
            var books = await _context.books
                .Include(b => b.publisher)  // lowercase 'publisher'
                .Include(b => b.book_Authors)  // lowercase 'book_Authors'
                    .ThenInclude(ba => ba.author)  // lowercase 'author'
                .ToListAsync();

            return books.Select(MapToBookResponseDto).ToList();
        }

        public async Task<BookResponseDto> GetBookByIdAsync(int id)
        {
            var book = await _context.books
                .Include(b => b.publisher)
                .Include(b => b.book_Authors)
                    .ThenInclude(ba => ba.author)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null) return null;

            return MapToBookResponseDto(book);
        }

        public async Task<BookResponseDto> CreateBookAsync(BookCreateDto createDto)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(createDto.Title))
                throw new ArgumentException("Title is required");

            if (string.IsNullOrWhiteSpace(createDto.Description))
                throw new ArgumentException("Description is required");

            // Check if publisher exists
            var publisherExists = await _context.publishers.AnyAsync(p => p.Id == createDto.PublisherId);
            if (!publisherExists)
                throw new ArgumentException($"Publisher with ID {createDto.PublisherId} does not exist");

            // Create book entity
            var book = new Book
            {
                Title = createDto.Title.Trim(),
                Description = createDto.Description,
                PublisherId = createDto.PublisherId
            };

            // Save to database
            await _context.books.AddAsync(book);
            await _context.SaveChangesAsync();

            // Get the created book with details
            var createdBook = await _context.books
                .Include(b => b.publisher)
                .Include(b => b.book_Authors)
                    .ThenInclude(ba => ba.author)
                .FirstOrDefaultAsync(b => b.Id == book.Id);

            return MapToBookResponseDto(createdBook);
        }

        public async Task<BookResponseDto> UpdateBookAsync(int id, BookUpdateDto updateDto)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(updateDto.Title))
                throw new ArgumentException("Title is required");

            if (string.IsNullOrWhiteSpace(updateDto.Description))
                throw new ArgumentException("Description is required");

            // Find existing book
            var book = await _context.books.FindAsync(id);
            if (book == null) return null;

            // Check if publisher exists
            var publisherExists = await _context.publishers.AnyAsync(p => p.Id == updateDto.PublisherId);
            if (!publisherExists)
                throw new ArgumentException($"Publisher with ID {updateDto.PublisherId} does not exist");

            // Update book properties
            book.Title = updateDto.Title.Trim();
            book.Description = updateDto.Description;
            book.PublisherId = updateDto.PublisherId;

            // Save changes
            _context.Entry(book).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            // Get the updated book with details
            var updatedBook = await _context.books
                .Include(b => b.publisher)
                .Include(b => b.book_Authors)
                    .ThenInclude(ba => ba.author)
                .FirstOrDefaultAsync(b => b.Id == book.Id);

            return MapToBookResponseDto(updatedBook);
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.books.FindAsync(id);
            if (book == null) return false;

            _context.books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<BookResponseDto>> GetBooksByPublisherIdAsync(int publisherId)
        {
            var books = await _context.books
                .Where(b => b.PublisherId == publisherId)
                .Include(b => b.publisher)
                .ToListAsync();

            return books.Select(MapToBookResponseDto).ToList();
        }

        public async Task<IEnumerable<BookResponseDto>> SearchBooksByTitleAsync(string title)
        {
            var books = await _context.books
                .Where(b => b.Title.Contains(title))
                .Include(b => b.publisher)
                .ToListAsync();

            return books.Select(MapToBookResponseDto).ToList();
        }

        // Helper method to map Book entity to BookResponseDto
        private BookResponseDto MapToBookResponseDto(Book book)
        {
            if (book == null) return null;

            return new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                PublisherId = book.PublisherId,
                PublisherName = book.publisher?.Name,  // lowercase 'publisher'
                Authors = book.book_Authors?.Select(ba => new AuthorInfoDto  // lowercase 'book_Authors'
                {
                    Id = ba.author?.Id ?? 0,  // lowercase 'author'
                    Name = ba.author?.Name ?? "Unknown"
                }).ToList() ?? new List<AuthorInfoDto>()
            };
        }
    }
}
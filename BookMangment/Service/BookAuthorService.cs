using BookMangment.Data;
using BookMangment.Model;
using Microsoft.EntityFrameworkCore;

namespace BookMangment.Repositories
{
    public class BookAuthorService : IBookAuthorRepository
    {
        private readonly DbContextApp _context;

        public BookAuthorService(DbContextApp context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book_Author>> GetAllAsync()
        {
            return await _context.Book_Authors
                .Include(ba => ba.books)
                .Include(ba => ba.author)
                .ToListAsync();
        }

        public async Task<Book_Author> GetByIdAsync(int id)
        {
            return await _context.Book_Authors
                .Include(ba => ba.books)
                .Include(ba => ba.author)
                .FirstOrDefaultAsync(ba => ba.Id == id);
        }

        public async Task<Book_Author> AddAsync(Book_Author bookAuthor)
        {
            await _context.Book_Authors.AddAsync(bookAuthor);
            await _context.SaveChangesAsync();
            return bookAuthor;
        }

        public async Task<Book_Author> UpdateAsync(Book_Author bookAuthor)
        {
            _context.Entry(bookAuthor).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return bookAuthor;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var bookAuthor = await _context.Book_Authors.FindAsync(id);
            if (bookAuthor == null)
                return false;

            _context.Book_Authors.Remove(bookAuthor);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteByBookAndAuthorAsync(int bookId, int authorId)
        {
            var bookAuthor = await _context.Book_Authors
                .FirstOrDefaultAsync(ba => ba.BookId == bookId && ba.AuthorId == authorId);

            if (bookAuthor == null)
                return false;

            _context.Book_Authors.Remove(bookAuthor);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Book_Author>> GetByBookIdAsync(int bookId)
        {
            return await _context.Book_Authors
                .Where(ba => ba.BookId == bookId)
                .Include(ba => ba.author)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book_Author>> GetByAuthorIdAsync(int authorId)
        {
            return await _context.Book_Authors
                .Where(ba => ba.AuthorId == authorId)
                .Include(ba => ba.books)
                .ToListAsync();
        }
    }
}
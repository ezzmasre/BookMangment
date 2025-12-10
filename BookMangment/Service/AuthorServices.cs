using BookMangment.Data;
using BookMangment.Model;
using BookMangment.Reposotiry;
using Microsoft.EntityFrameworkCore;

namespace BookMangment.Repositories
{
    public class AuthorServices : IAuthorRepository
    {
        private readonly DbContextApp _context;

        public AuthorServices(DbContextApp context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _context.authors.ToListAsync();
        }

        public async Task<Author> GetByIdAsync(int id)
        {
            return await _context.authors.FindAsync(id);
        }

        public async Task<Author> AddAsync(Author author)
        {
            await _context.authors.AddAsync(author);
            await _context.SaveChangesAsync();
            return author;
        }

        public async Task<Author> UpdateAsync(Author author)
        {
            _context.Entry(author).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return author;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var author = await _context.authors.FindAsync(id);
            if (author == null)
                return false;

            _context.authors.Remove(author);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
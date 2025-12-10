using BookMangment.Data;
using BookMangment.Model;
using Microsoft.EntityFrameworkCore;

namespace BookMangment.Repositories
{
    public class PublisherService : IPublisherRepository
    {
        private readonly DbContextApp _context;

        public PublisherService(DbContextApp context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<Publisher> Data, int TotalCount)> GetAllAsync(
     string sort, int pageNumber=1, int pageSize = 10)
        {
            var query = _context.publishers.AsQueryable();

            if (!string.IsNullOrEmpty(sort))
                query = query.Where(p => p.Name.Contains(sort));

            int totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }


        public async Task<Publisher> GetByIdAsync(int id)
        {
            return await _context.publishers.FindAsync(id);
        }

        public async Task<Publisher> AddAsync(Publisher publisher)
        {
            await _context.publishers.AddAsync(publisher);
            await _context.SaveChangesAsync();
            return publisher;
        }

        public async Task<Publisher> UpdateAsync(Publisher publisher)
        {
            _context.Entry(publisher).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return publisher;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var publisher = await _context.publishers.FindAsync(id);
            if (publisher == null)
                return false;

            _context.publishers.Remove(publisher);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
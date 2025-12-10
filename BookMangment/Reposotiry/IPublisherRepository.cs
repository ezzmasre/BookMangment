using BookMangment.Model;

namespace BookMangment.Repositories
{
    public interface IPublisherRepository
    {
        Task<(IEnumerable<Publisher> Data, int TotalCount)> GetAllAsync(
             string sort, int pageNumber, int pageSize);
        Task<Publisher> GetByIdAsync(int id);
        Task<Publisher> AddAsync(Publisher publisher);
        Task<Publisher> UpdateAsync(Publisher publisher);
        Task<bool> DeleteAsync(int id);
    }
}
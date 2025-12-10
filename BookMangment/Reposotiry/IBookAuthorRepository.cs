// BookMangment/Repositories/IBookAuthorRepository.cs
using BookMangment.Model;

namespace BookMangment.Repositories
{
    public interface IBookAuthorRepository
    {
        Task<IEnumerable<Book_Author>> GetAllAsync();
        Task<Book_Author> GetByIdAsync(int id);
        Task<Book_Author> AddAsync(Book_Author bookAuthor);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteByBookAndAuthorAsync(int bookId, int authorId);
        Task<IEnumerable<Book_Author>> GetByBookIdAsync(int bookId);
        Task<IEnumerable<Book_Author>> GetByAuthorIdAsync(int authorId);
    }
}
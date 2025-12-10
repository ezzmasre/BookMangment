// BookMangment/Services/IBookService.cs
using BookMangment.DTOs;
using BookMangment.Model;

namespace BookMangment.Services
{
    public interface IBookService
    {
        Task<IEnumerable<BookResponseDto>> GetAllBooksAsync();
        Task<BookResponseDto> GetBookByIdAsync(int id);
        Task<BookResponseDto> CreateBookAsync(BookCreateDto createDto);
        Task<BookResponseDto> UpdateBookAsync(int id, BookUpdateDto updateDto);
        Task<bool> DeleteBookAsync(int id);
        Task<IEnumerable<BookResponseDto>> GetBooksByPublisherIdAsync(int publisherId);
        Task<IEnumerable<BookResponseDto>> SearchBooksByTitleAsync(string title);
    }
}
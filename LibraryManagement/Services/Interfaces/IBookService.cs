using LibraryManagement.Models.DTOs;
using LibraryManagement.Models.Entities;

namespace LibraryManagement.Services.Interfaces
{
    public interface IBookService
    {
        Task AddBookAsync(BookDTO book);
        Task<Book?> GetBookByNameAsync(string name);
    }
}

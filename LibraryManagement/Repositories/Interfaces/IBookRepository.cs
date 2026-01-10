using LibraryManagement.Models.DTOs;
using LibraryManagement.Models.Entities;

namespace LibraryManagement.Repositories.Interfaces
{
    public interface IBookRepository
    {
        Task AddBookAsync(BookDTO book);
        Task<Book?> GetBookByNameAsync(string name);
    }
}

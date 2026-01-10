using LibraryManagement.Models.DTOs;
using LibraryManagement.Models.Entities;
using LibraryManagement.Repositories.Interfaces;
using LibraryManagement.Services.Interfaces;

namespace LibraryManagement.Services
{
    public class BookService : IBookService
    {
        public IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task AddBookAsync(BookDTO book)
        {
            await _bookRepository.AddBookAsync(book);

        }

        public async Task<Book?> GetBookByNameAsync(string name)
        {
            return await _bookRepository.GetBookByNameAsync(name);
        }
    }
}

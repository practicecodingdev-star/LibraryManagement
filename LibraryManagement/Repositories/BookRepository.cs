using LibraryManagement.Data;
using LibraryManagement.Models.DTOs;
using LibraryManagement.Models.Entities;
using LibraryManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Repositories
{
    public class BookRepository : IBookRepository
    {
        public readonly LibraryContext _context;

        public BookRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task AddBookAsync(BookDTO book)
        {
            var IsExisted = await _context.Books.AnyAsync(b =>
                b.Title.ToLower() == book.Title.ToLower() &&
                b.Author.ToLower() == book.Author.ToLower() &&
                b.PublishYear == book.PublishYear
            );
            if (IsExisted != false)
            {
                throw new Exception("Book already exists");
            }
            var newBook = new Book {
                Author = book.Author,
                Title = book.Title,
                TotalCopies = book.TotalCopies,
                AvailableCopies = book.AvailableCopies,
                PublishYear = book.PublishYear,
                IsActive = book.IsActive,
            };
            await _context.Books.AddAsync(newBook);
            await _context.SaveChangesAsync();
        }

        public async Task<Book?> GetBookByNameAsync(string name)
        {
            return await _context.Books.FirstOrDefaultAsync(book => book.Title == name);
        }
    }
}

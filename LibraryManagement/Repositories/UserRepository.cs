using LibraryManagement.Data;
using LibraryManagement.Models.Entities;
using LibraryManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Repositories
{
    public class UserRepository : IUserRepository
    {
        public readonly LibraryContext _context;
        public UserRepository(LibraryContext context)
        {
            _context = context;
        }
        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }
        public async Task<int> UpdateLibrarianRole(Guid id)
        {
            return await _context.Users.Where(u => u.Id == (id)).ExecuteUpdateAsync(u => u.SetProperty(x => x.Role, UserRole.Librarian));
        }
    }
}

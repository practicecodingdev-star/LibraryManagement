using LibraryManagement.Models.Entities;

namespace LibraryManagement.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task AddAsync(User user);
        Task<int> UpdateLibrarianRole(Guid id);
    }
}

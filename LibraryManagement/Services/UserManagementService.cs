using LibraryManagement.Repositories.Interfaces;
using LibraryManagement.Services.Interfaces;

namespace LibraryManagement.Services
{
    public class UserManagementService : IUserManagementService
    {
        public IUserRepository userRepository;

        public UserManagementService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        public async Task UpdateRole(Guid Id)
        {
            await userRepository.UpdateLibrarianRole(Id);
        }
    }
}

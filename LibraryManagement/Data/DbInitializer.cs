using LibraryManagement.Models.Entities;

namespace LibraryManagement.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(LibraryContext context)
        {
            if (context.Users.Any(u => u.Role == UserRole.Admin))
            {
                return;
            }
            var admin = new User {
                Id = new Guid(),
                Username = "Admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("abc123"),
                CreatedAt = DateTime.UtcNow,
                Role = UserRole.Admin
            };
            await context.Users.AddAsync(admin);
            await context.SaveChangesAsync();
        }
    }
}

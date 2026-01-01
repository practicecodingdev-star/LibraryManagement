namespace LibraryManagement.Models.Entities
{
    public enum UserRole
    {
        Admin = 0,
        Librarian = 1,
        Customer = 2
    }
    public class User
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; } = UserRole.Customer;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

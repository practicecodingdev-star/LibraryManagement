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
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public ICollection<Borrow> borrows { get; set; } = new List<Borrow>();
        public ICollection<Reservation> reservations { get; set; } = new List<Reservation>();
        public ICollection<Notification> notifications { get; set; } = new List<Notification>();
    }
}

namespace LibraryManagement.Models.Entities
{
    public enum BorrowStatus
    {
        Borrowed = 0,
        Returned = 1,
        Overdue = 2
    }
    public class Borrow
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public DateTimeOffset BorrowedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset DueDate { get; set; }
        public DateTimeOffset? ReturnedAt { get; set; }
        public BorrowStatus Status { get; set; } = BorrowStatus.Borrowed;
        public User user { get; set; }
        public ICollection<Book> books { get; set; } = new List<Book>();
        public Fine fine { get; set; }
    }
}

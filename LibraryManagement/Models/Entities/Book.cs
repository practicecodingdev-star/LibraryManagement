namespace LibraryManagement.Models.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublishYear { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public ICollection<Borrow> borrows { get; set; } = new List<Borrow>();
        public ICollection<Reservation> reservations { get; set; } = new List<Reservation>();
    }
}

namespace LibraryManagement.Models.Entities
{
    public enum ReservationStatus
    {
        Active = 0,
        Cancelled = 1,
        Expired = 2
    }
    public class Reservation
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public DateTimeOffset ReservedAt { get; set; }
        public DateTimeOffset ExpiredAt { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.Active;
        public User user { get; set; }
        public ICollection<Book> books = new List<Book>();
    }
}

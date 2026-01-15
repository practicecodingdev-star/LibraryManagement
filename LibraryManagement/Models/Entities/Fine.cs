namespace LibraryManagement.Models.Entities
{
    public class Fine
    {

        public int Id { get; set; }
        public int? BorrowId { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public bool IsPaid { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public Borrow borrow { get; set; }
    }
}

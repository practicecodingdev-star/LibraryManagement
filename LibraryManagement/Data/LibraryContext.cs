using LibraryManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagement.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Borrow> Borrows { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Fine> Fines { get; set; }
        public DbSet<Notification> notifications { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasMany(u => u.borrows).
                WithOne(b => b.user).HasForeignKey(b => b.UserId);
            modelBuilder.Entity<Book>().HasMany(b => b.borrows).
                WithMany(b => b.books).UsingEntity(e => e.ToTable("Books_Borrows"));
            modelBuilder.Entity<User>().HasMany(u => u.reservations).
               WithOne(r => r.user).HasForeignKey(r => r.UserId);
            modelBuilder.Entity<Book>().HasMany(b => b.reservations).
                WithMany(r => r.books).UsingEntity(e => e.ToTable("Books_Reservations"));
            modelBuilder.Entity<Borrow>().HasOne(b => b.fine).
                WithOne(f => f.borrow).HasForeignKey<Fine>(f => f.BorrowId);
            modelBuilder.Entity<User>().HasMany(u => u.notifications).
                WithOne(n => n.user).HasForeignKey(n => n.UserId);
        }
    }

}

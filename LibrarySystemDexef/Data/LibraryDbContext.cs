using LibrarySystem.Entities;
using LibrarySystemDexef.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Data
{
    /// <summary>
    /// Represents the main database context of the system, 
    /// including Identity tables and library entities.
    /// </summary>
    public class LibraryDbContext : IdentityDbContext<ApplicationUser>
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Represents the Books table in the database.
        /// </summary>
        public DbSet<Book> Books { get; set; }

        /// <summary>
        /// Represents the BorrowedBooks table in the database.
        /// </summary>
        public DbSet<BorrowedBook> BorrowedBooks { get; set; }

        /// <summary>
        /// Configures entity relationships and default values.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Relationship: Book ↔ BorrowedBook
            builder.Entity<BorrowedBook>()
                   .HasOne(b => b.Book)
                   .WithMany(bk => bk.BorrowedBooks)
                   .HasForeignKey(b => b.BookId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship: ApplicationUser ↔ BorrowedBook
            builder.Entity<BorrowedBook>()
                   .HasOne(b => b.User)
                   .WithMany(u => u.BorrowedBooks)
                   .HasForeignKey(b => b.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Default values
            builder.Entity<Book>()
                   .Property(b => b.IsAvailable)
                   .HasDefaultValue(true);
        }
    }
}

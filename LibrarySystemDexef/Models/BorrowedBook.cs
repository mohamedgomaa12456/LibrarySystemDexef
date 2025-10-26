using LibrarySystemDexef.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibrarySystem.Entities
{
    /// <summary>
    /// Represents a record of a book borrowed by a user.
    /// </summary>
    public class BorrowedBook
    {
        /// <summary>
        /// Unique identifier for the borrowed record.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The ID of the borrowed book.
        /// </summary>
        [Required]
        public int BookId { get; set; }

        /// <summary>
        /// The ID of the user who borrowed the book.
        /// </summary>
        [Required]
        public string UserId { get; set; }

        /// <summary>
        /// The date when the book was borrowed.
        /// </summary>
        public DateTime BorrowedDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// The date when the book was returned (null if not yet returned).
        /// </summary>
        public DateTime? ReturnDate { get; set; }

        /// <summary>
        /// Navigation property linking to the borrowed book details.
        /// </summary>
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; }

        /// <summary>
        /// Navigation property linking to the user who borrowed the book.
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; }
    }
}

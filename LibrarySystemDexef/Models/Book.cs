using LibrarySystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace LibrarySystemDexef.Models
{
    /// <summary>
    /// Represents a book in the library system.
    /// </summary>
    [Index(nameof(Title))]
    [Index(nameof(Author))]
    public class Book
    {
        /// <summary>
        /// Unique identifier for the book.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The title of the book.
        /// </summary>
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        /// <summary>
        /// The author of the book.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Author { get; set; }

        /// <summary>
        /// The genre or category of the book (optional).
        /// </summary>
        [MaxLength(50)]
        public string? Genre { get; set; }

        /// <summary>
        /// The year in which the book was published.
        /// </summary>
        public int PublishedYear { get; set; }

        /// <summary>
        /// Indicates whether the book is currently available for borrowing.
        /// </summary>
        public bool IsAvailable { get; set; } = true;

        /// <summary>
        /// The list of borrowing records associated with this book.
        /// </summary>
        public ICollection<BorrowedBook>? BorrowedBooks { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.DTOs.BookDtos
{
    /// <summary>
    /// Represents the data required to create a new book.
    /// </summary>
    public class BookCreateDto
    {
        /// <summary>
        /// The title of the book.
        /// </summary>
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        /// <summary>
        /// The name of the author.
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
        /// The year the book was published.
        /// </summary>
        [Range(0, 9999)]
        public int PublishedYear { get; set; }
    }
}

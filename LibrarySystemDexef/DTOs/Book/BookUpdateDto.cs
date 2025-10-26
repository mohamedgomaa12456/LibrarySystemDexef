using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.DTOs.BookDtos
{
    /// <summary>
    /// Represents the data used to update an existing book.
    /// </summary>
    public class BookUpdateDto
    {
        /// <summary>
        /// The updated title of the book.
        /// </summary>
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        /// <summary>
        /// The updated author name.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Author { get; set; }

        /// <summary>
        /// The updated genre or category of the book (optional).
        /// </summary>
        [MaxLength(50)]
        public string? Genre { get; set; }

        /// <summary>
        /// The updated year the book was published.
        /// </summary>
        [Range(0, 9999)]
        public int PublishedYear { get; set; }

        /// <summary>
        /// Defines whether the book is available for borrowing.
        /// </summary>
        public bool IsAvailable { get; set; }
    }
}

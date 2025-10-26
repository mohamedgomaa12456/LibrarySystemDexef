using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.DTOs.BorrowDtos
{
    /// <summary>
    /// Represents the data required to borrow a book.
    /// </summary>
    public class BorrowRequestDto
    {
        /// <summary>
        /// The ID of the book the user wants to borrow.
        /// </summary>
        [Required]
        public int BookId { get; set; }
    }
}

namespace LibrarySystem.DTOs.BorrowDtos
{
    /// <summary>
    /// Represents the details of a borrowed book record for a user.
    /// </summary>
    public class BorrowedBookViewDto
    {
        /// <summary>
        /// The unique identifier of the borrowing record.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The ID of the borrowed book.
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// The title of the borrowed book (for display purposes).
        /// </summary>
        public string BookTitle { get; set; }

        /// <summary>
        /// The date when the book was borrowed.
        /// </summary>
        public DateTime BorrowedDate { get; set; }

        /// <summary>
        /// The date when the book was returned (if applicable).
        /// </summary>
        public DateTime? ReturnDate { get; set; }
    }
}

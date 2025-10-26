using LibrarySystem.DTOs.BorrowDtos;

namespace LibrarySystem.Services
{
    /// <summary>
    /// Defines all operations related to borrowing and returning books.
    /// </summary>
    public interface IBorrowService
    {
        /// <summary>
        /// Retrieves all books currently borrowed by a specific user.
        /// </summary>
        /// <param name="userId">The unique ID of the user.</param>
        /// <returns>A list of borrowed books belonging to the user.</returns>
        Task<IEnumerable<BorrowedBookViewDto>> GetUserBorrowedBooksAsync(string userId);

        /// <summary>
        /// Allows a user to borrow a book using its ID.
        /// </summary>
        /// <param name="userId">The unique ID of the user borrowing the book.</param>
        /// <param name="bookId">The ID of the book to be borrowed.</param>
        /// <returns>A message indicating whether the borrowing was successful or failed.</returns>
        Task<string> BorrowBookAsync(string userId, int bookId);

        /// <summary>
        /// Allows a user to return a borrowed book.
        /// </summary>
        /// <param name="userId">The unique ID of the user returning the book.</param>
        /// <param name="bookId">The ID of the book being returned.</param>
        /// <returns>
        /// A tuple containing a success flag and a message describing the result.
        /// </returns>
        Task<(bool Success, string Message)> ReturnBookAsync(string userId, int bookId);
    }
}

using LibrarySystem.Entities;

namespace LibrarySystem.Interfaces
{
    /// <summary>
    /// Defines methods for managing and retrieving borrowed book records.
    /// Inherits from IGenericRepository to include basic CRUD operations.
    /// </summary>
    public interface IBorrowRepository : IGenericRepository<BorrowedBook>
    {
        /// <summary>
        /// Retrieves all books currently borrowed by a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of borrowed books for the given user.</returns>
        Task<IEnumerable<BorrowedBook>> GetBorrowedBooksByUserAsync(string userId);

        /// <summary>
        /// Retrieves an active borrow record for a specific user and book.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="bookId">The ID of the borrowed book.</param>
        /// <returns>The active borrow record if it exists, otherwise null.</returns>
        Task<BorrowedBook?> GetActiveBorrowAsync(string userId, int bookId);
    }
}

using LibrarySystem.Data;
using LibrarySystem.Entities;
using LibrarySystem.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Repositories
{
    /// <summary>
    /// Repository responsible for handling database operations 
    /// related to borrowed books.
    /// </summary>
    public class BorrowRepository : GenericRepository<BorrowedBook>, IBorrowRepository
    {
        public BorrowRepository(LibraryDbContext context) : base(context) { }

        /// <summary>
        /// Retrieves all borrowed books for a specific user, 
        /// including related book details.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of borrowed books associated with the user.</returns>
        public async Task<IEnumerable<BorrowedBook>> GetBorrowedBooksByUserAsync(string userId)
        {
            return await _context.BorrowedBooks
                .Include(b => b.Book)
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves the active borrow record for a given user and book.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="bookId">The ID of the book.</param>
        /// <returns>
        /// The active borrow record if it exists, 
        /// otherwise null.
        /// </returns>
        public async Task<BorrowedBook?> GetActiveBorrowAsync(string userId, int bookId)
        {
            return await _context.BorrowedBooks
                .FirstOrDefaultAsync(b => b.UserId == userId && b.BookId == bookId && b.ReturnDate == null);
        }
    }
}

using AutoMapper;
using LibrarySystem.DTOs.BorrowDtos;
using LibrarySystem.Entities;
using LibrarySystem.Interfaces;

namespace LibrarySystem.Services
{
    /// <summary>
    /// Handles borrowing and returning operations for users.
    /// </summary>
    public class BorrowService : IBorrowService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BorrowService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        /// <summary>
        /// Retrieves all books currently borrowed by a specific user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <returns>List of borrowed books for the user.</returns>
        public async Task<IEnumerable<BorrowedBookViewDto>> GetUserBorrowedBooksAsync(string userId)
        {
            var borrowedBooks = await _unitOfWork.Borrows.GetBorrowedBooksByUserAsync(userId);
            return _mapper.Map<IEnumerable<BorrowedBookViewDto>>(borrowedBooks);
        }

        /// <summary>
        /// Allows a user to borrow a book.
        /// </summary>
        /// <param name="userId">The ID of the user borrowing the book.</param>
        /// <param name="bookId">The ID of the book to borrow.</param>
        /// <returns>A message indicating the result of the borrowing process.</returns>
        public async Task<string> BorrowBookAsync(string userId, int bookId)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(bookId);
            if (book == null)
                return "The requested book was not found.";

            if (!book.IsAvailable)
                return "The book is currently unavailable.";

            var existingBorrow = await _unitOfWork.Borrows.GetActiveBorrowAsync(userId, bookId);
            if (existingBorrow != null)
                return "You have already borrowed this book.";

            var borrowed = new BorrowedBook
            {
                BookId = bookId,
                UserId = userId,
                BorrowedDate = DateTime.UtcNow
            };

            await _unitOfWork.Borrows.AddAsync(borrowed);

            book.IsAvailable = false;
            _unitOfWork.Books.Update(book);

            await _unitOfWork.CompleteAsync();
            return "Book borrowed successfully.";
        }

        /// <summary>
        /// Allows a user to return a borrowed book.
        /// </summary>
        /// <param name="userId">The ID of the user returning the book.</param>
        /// <param name="bookId">The ID of the book being returned.</param>
        /// <returns>A tuple indicating success and a message describing the result.</returns>
        public async Task<(bool Success, string Message)> ReturnBookAsync(string userId, int bookId)
        {
            var borrow = await _unitOfWork.Borrows.GetActiveBorrowAsync(userId, bookId);
            if (borrow == null)
                return (false, "No active borrow record found for this book.");

            // Apply 14-day borrowing policy
            var dueDate = borrow.BorrowedDate.AddDays(14);
            bool isLate = DateTime.UtcNow > dueDate;

            borrow.ReturnDate = DateTime.UtcNow;
            _unitOfWork.Borrows.Update(borrow);

            var book = await _unitOfWork.Books.GetByIdAsync(bookId);
            if (book != null)
            {
                book.IsAvailable = true;
                _unitOfWork.Books.Update(book);
            }

            await _unitOfWork.CompleteAsync();

            if (isLate)
                return (true, "Book returned successfully, but it was returned after the allowed 14-day period.");

            return (true, "Book returned on time successfully.");
        }
    }
}

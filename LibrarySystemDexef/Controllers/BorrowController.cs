using LibrarySystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibrarySystem.Controllers
{
    /// <summary>
    /// Manages book borrowing and returning operations for users.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BorrowController : ControllerBase
    {
        private readonly IBorrowService _borrowService;

        public BorrowController(IBorrowService borrowService)
        {
            _borrowService = borrowService;
        }

        /// <summary>
        /// Retrieves all books currently borrowed by the logged-in user.
        /// </summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyBorrowedBooks()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _borrowService.GetUserBorrowedBooksAsync(userId);
            return Ok(result);
        }

        /// <summary>
        /// Allows the logged-in user to borrow a book by its ID.
        /// </summary>
        /// <param name="bookId">The ID of the book to borrow.</param>
        [HttpPost("borrow/{bookId}")]
        public async Task<IActionResult> BorrowBook(int bookId)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _borrowService.BorrowBookAsync(userId, bookId);

            if (result.StartsWith("Error") || result.StartsWith("Warning"))
                return BadRequest(new { message = result });

            return Ok(new { message = result });
        }

        /// <summary>
        /// Allows the logged-in user to return a borrowed book.
        /// </summary>
        /// <param name="bookId">The ID of the book to return.</param>
        [HttpPost("return/{bookId}")]
        public async Task<IActionResult> ReturnBook(int bookId)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var (Success, Message) = await _borrowService.ReturnBookAsync(userId, bookId);

            if (!Success)
                return BadRequest(new { message = Message });

            return Ok(new { message = Message });
        }
    }
}

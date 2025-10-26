using LibrarySystem.DTOs.BookDtos;
using LibrarySystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Controllers
{
    /// <summary>
    /// Manages all book-related operations in the library.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        /// <summary>
        /// Retrieves all books with optional filters (title, author) and pagination.
        /// </summary>
        /// <param name="title">Filter by book title (optional).</param>
        /// <param name="author">Filter by author name (optional).</param>
        /// <param name="pageNumber">Current page number (default: 1).</param>
        /// <param name="pageSize">Number of items per page (default: 10).</param>
        /// <param name="sortBy">Field to sort by (default: Title).</param>
        /// <param name="sortDirection">Sort direction (asc or desc).</param>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? title,
            [FromQuery] string? author,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = "Title",
            [FromQuery] string? sortDirection = "asc")
        {
            var result = await _bookService.GetAllBooksAsync(title, author, pageNumber, pageSize, sortBy, sortDirection);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves details of a specific book by its ID.
        /// </summary>
        /// <param name="id">Book ID.</param>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
                return NotFound(new { message = "Book not found." });

            return Ok(book);
        }

        /// <summary>
        /// Adds a new book to the library (Admin only).
        /// </summary>
        /// <param name="dto">Book data to be added.</param>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddBook([FromBody] BookCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var addedBook = await _bookService.AddBookAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = addedBook.Id }, addedBook);
        }

        /// <summary>
        /// Updates an existing book (Admin only).
        /// </summary>
        /// <param name="id">ID of the book to update.</param>
        /// <param name="dto">Updated book data.</param>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] BookUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _bookService.UpdateBookAsync(id, dto);
            if (!result)
                return NotFound(new { message = "Book not found for update." });

            return Ok(new { message = "Book updated successfully." });
        }

        /// <summary>
        /// Deletes a book by its ID (Admin only).
        /// </summary>
        /// <param name="id">ID of the book to delete.</param>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var result = await _bookService.DeleteBookAsync(id);
            if (!result)
                return NotFound(new { message = "Book not found for deletion." });

            return Ok(new { message = "Book deleted successfully." });
        }
    }
}

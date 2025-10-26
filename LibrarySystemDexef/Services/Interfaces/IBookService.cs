using LibrarySystem.DTOs.BookDtos;
using LibrarySystemDexef.DTOs.Book;

namespace LibrarySystem.Services
{
    /// <summary>
    /// Defines all operations related to managing books in the library system.
    /// </summary>
    public interface IBookService
    {
        /// <summary>
        /// Retrieves all books with optional filtering by title or author,
        /// and supports pagination and sorting.
        /// </summary>
        /// <param name="title">Filter by book title (optional).</param>
        /// <param name="author">Filter by author name (optional).</param>
        /// <param name="pageNumber">Current page number for pagination.</param>
        /// <param name="pageSize">Number of items per page.</param>
        /// <param name="sortBy">Property to sort by (e.g., Title, Author).</param>
        /// <param name="sortDirection">Sorting direction: asc or desc.</param>
        /// <returns>A paged list of books that match the filter criteria.</returns>
        Task<PagedResultDto<BookViewDto>> GetAllBooksAsync(
            string? title,
            string? author,
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortDirection);

        /// <summary>
        /// Retrieves detailed information about a specific book by its ID.
        /// </summary>
        /// <param name="id">The ID of the book.</param>
        /// <returns>The book details if found, otherwise null.</returns>
        Task<BookViewDto?> GetBookByIdAsync(int id);

        /// <summary>
        /// Adds a new book to the system (Admin only).
        /// </summary>
        /// <param name="dto">Book creation data.</param>
        /// <returns>The newly created book details.</returns>
        Task<BookViewDto> AddBookAsync(BookCreateDto dto);

        /// <summary>
        /// Updates an existing book (Admin only).
        /// </summary>
        /// <param name="id">The ID of the book to update.</param>
        /// <param name="dto">Updated book data.</param>
        /// <returns>True if the book was updated successfully, otherwise false.</returns>
        Task<bool> UpdateBookAsync(int id, BookUpdateDto dto);

        /// <summary>
        /// Deletes a book by its ID (Admin only).
        /// </summary>
        /// <param name="id">The ID of the book to delete.</param>
        /// <returns>True if the book was deleted successfully, otherwise false.</returns>
        Task<bool> DeleteBookAsync(int id);
    }
}

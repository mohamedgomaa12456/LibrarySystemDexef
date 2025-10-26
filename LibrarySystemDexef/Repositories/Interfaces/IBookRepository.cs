using LibrarySystem.Entities;
using LibrarySystemDexef.Models;

namespace LibrarySystem.Interfaces
{
    /// <summary>
    /// Defines additional data access methods specific to the Book entity.
    /// Extends the generic repository with book-specific queries.
    /// </summary>
    public interface IBookRepository : IGenericRepository<Book>
    {
        /// <summary>
        /// Retrieves books that match the given title or author filters.
        /// </summary>
        /// <param name="title">Optional book title filter.</param>
        /// <param name="author">Optional author name filter.</param>
        /// <returns>A collection of books that match the given filters.</returns>
        Task<IEnumerable<Book>> GetBooksWithFilterAsync(string? title, string? author);

        /// <summary>
        /// Returns a queryable list of books for advanced operations (filtering, sorting, etc.).
        /// </summary>
        IQueryable<Book> GetQueryable();
    }
}

using LibrarySystem.Data;
using LibrarySystem.Entities;
using LibrarySystem.Interfaces;
using LibrarySystemDexef.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Repositories
{
    /// <summary>
    /// Handles data access operations related to books in the database.
    /// Inherits from GenericRepository and implements book-specific queries.
    /// </summary>
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(LibraryDbContext context) : base(context) { }

        /// <summary>
        /// Retrieves books that match the given title or author filters.
        /// </summary>
        /// <param name="title">Optional filter for the book title.</param>
        /// <param name="author">Optional filter for the author name.</param>
        /// <returns>A list of books that match the filters.</returns>
        public async Task<IEnumerable<Book>> GetBooksWithFilterAsync(string? title, string? author)
        {
            var query = _context.Books.AsQueryable();

            if (!string.IsNullOrEmpty(title))
                query = query.Where(b => b.Title.Contains(title));

            if (!string.IsNullOrEmpty(author))
                query = query.Where(b => b.Author.Contains(author));

            return await query.ToListAsync();
        }

        /// <summary>
        /// Returns a queryable collection of books for advanced queries and filtering.
        /// </summary>
        public IQueryable<Book> GetQueryable()
        {
            return _context.Books.AsQueryable();
        }
    }
}

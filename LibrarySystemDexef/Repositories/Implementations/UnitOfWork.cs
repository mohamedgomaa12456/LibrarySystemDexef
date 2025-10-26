using LibrarySystem.Data;
using LibrarySystem.Interfaces;

namespace LibrarySystem.Repositories
{
    /// <summary>
    /// Implements the Unit of Work pattern to manage repositories
    /// and ensure all database operations are performed as a single transaction.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LibraryDbContext _context;

        /// <summary>
        /// Provides access to book-related database operations.
        /// </summary>
        public IBookRepository Books { get; }

        /// <summary>
        /// Provides access to borrow-related database operations.
        /// </summary>
        public IBorrowRepository Borrows { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="UnitOfWork"/> class.
        /// </summary>
        /// <param name="context">The database context used for transactions.</param>
        /// <param name="bookRepository">The repository handling book operations.</param>
        /// <param name="borrowRepository">The repository handling borrow operations.</param>
        public UnitOfWork(
            LibraryDbContext context,
            IBookRepository bookRepository,
            IBorrowRepository borrowRepository)
        {
            _context = context;
            Books = bookRepository;
            Borrows = borrowRepository;
        }

        /// <summary>
        /// Saves all pending changes to the database as a single transaction.
        /// </summary>
        /// <returns>The number of state entries written to the database.</returns>
        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Disposes of the database context and frees resources.
        /// </summary>
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}

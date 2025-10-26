namespace LibrarySystem.Interfaces
{
    /// <summary>
    /// Represents the Unit of Work pattern, used to manage 
    /// multiple repositories and handle database transactions 
    /// in a single coordinated operation.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Repository for managing book-related operations.
        /// </summary>
        IBookRepository Books { get; }

        /// <summary>
        /// Repository for managing borrow-related operations.
        /// </summary>
        IBorrowRepository Borrows { get; }

        /// <summary>
        /// Commits all pending changes to the database as a single transaction.
        /// </summary>
        /// <returns>The number of state entries written to the database.</returns>
        Task<int> CompleteAsync();
    }
}

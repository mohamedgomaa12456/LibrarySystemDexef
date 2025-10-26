using System.Linq.Expressions;

namespace LibrarySystem.Interfaces
{
    /// <summary>
    /// Provides a set of generic CRUD operations for any entity type.
    /// </summary>
    /// <typeparam name="T">The type of entity this repository manages.</typeparam>
    public interface IGenericRepository<T> where T : class
    {
        /// <summary>
        /// Retrieves all records of the specified entity type.
        /// </summary>
        /// <returns>A collection of all entities.</returns>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Retrieves a single entity by its unique identifier.
        /// </summary>
        /// <param name="id">The unique ID of the entity.</param>
        /// <returns>The entity if found, otherwise null.</returns>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Finds entities that match a specific condition.
        /// </summary>
        /// <param name="predicate">The condition used to filter entities.</param>
        /// <returns>A collection of matching entities.</returns>
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Adds a new entity to the database.
        /// </summary>
        /// <param name="entity">The entity to be added.</param>
        Task AddAsync(T entity);

        /// <summary>
        /// Updates an existing entity.
        /// </summary>
        /// <param name="entity">The entity with updated data.</param>
        void Update(T entity);

        /// <summary>
        /// Removes an existing entity from the database.
        /// </summary>
        /// <param name="entity">The entity to be deleted.</param>
        void Remove(T entity);
    }
}

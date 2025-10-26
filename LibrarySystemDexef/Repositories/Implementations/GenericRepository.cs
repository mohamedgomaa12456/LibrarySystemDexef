using LibrarySystem.Data;
using LibrarySystem.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LibrarySystem.Repositories
{
    /// <summary>
    /// A generic repository that provides basic CRUD operations 
    /// for any entity type using Entity Framework Core.
    /// </summary>
    /// <typeparam name="T">The type of entity managed by this repository.</typeparam>
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly LibraryDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(LibraryDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        /// <summary>
        /// Retrieves all records from the database.
        /// </summary>
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        /// <summary>
        /// Retrieves a specific record by its unique identifier.
        /// </summary>
        /// <param name="id">The unique ID of the entity.</param>
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        /// <summary>
        /// Finds records that match the given condition.
        /// </summary>
        /// <param name="predicate">The filtering condition.</param>
        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        /// <summary>
        /// Adds a new record to the database.
        /// </summary>
        /// <param name="entity">The entity to be added.</param>
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        /// <summary>
        /// Updates an existing record in the database.
        /// </summary>
        /// <param name="entity">The entity with updated data.</param>
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        /// <summary>
        /// Removes a record from the database.
        /// </summary>
        /// <param name="entity">The entity to be deleted.</param>
        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }
    }
}

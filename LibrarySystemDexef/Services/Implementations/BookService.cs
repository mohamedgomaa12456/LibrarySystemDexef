using AutoMapper;
using LibrarySystem.DTOs.BookDtos;
using LibrarySystem.Entities;
using LibrarySystem.Interfaces;
using LibrarySystemDexef.DTOs.Book;
using LibrarySystemDexef.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace LibrarySystem.Services
{
    /// <summary>
    /// Handles all business logic related to book management, including caching, filtering, and pagination.
    /// </summary>
    public class BookService : IBookService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        public BookService(IUnitOfWork unitOfWork, IMapper mapper, IMemoryCache cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cache = cache;
        }

        /// <summary>
        /// Retrieves all books with optional filtering (by title or author), sorting, pagination, and caching.
        /// </summary>
        public async Task<PagedResultDto<BookViewDto>> GetAllBooksAsync(
            string? title,
            string? author,
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortDirection)
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            string cacheKey = $"books_{title}_{author}_{pageNumber}_{pageSize}_{sortBy}_{sortDirection}";

            // Try to get cached data first
            if (_cache.TryGetValue(cacheKey, out PagedResultDto<BookViewDto> cachedResult))
                return cachedResult;

            var query = _unitOfWork.Books.GetQueryable().AsNoTracking();

            // Filtering using LIKE
            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(b => EF.Functions.Like(b.Title, $"%{title}%"));

            if (!string.IsNullOrWhiteSpace(author))
                query = query.Where(b => EF.Functions.Like(b.Author, $"%{author}%"));

            // Sorting
            sortBy = string.IsNullOrWhiteSpace(sortBy) ? "Title" : sortBy;
            sortDirection = sortDirection?.ToLower() == "desc" ? "desc" : "asc";

            query = sortBy.ToLower() switch
            {
                "author" => sortDirection == "asc"
                    ? query.OrderBy(b => b.Author)
                    : query.OrderByDescending(b => b.Author),

                "publishedyear" => sortDirection == "asc"
                    ? query.OrderBy(b => b.PublishedYear)
                    : query.OrderByDescending(b => b.PublishedYear),

                _ => sortDirection == "asc"
                    ? query.OrderBy(b => b.Title)
                    : query.OrderByDescending(b => b.Title)
            };

            // Total count
            var totalCount = await query.CountAsync();

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BookViewDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Genre = b.Genre,
                    PublishedYear = b.PublishedYear,
                    IsAvailable = b.IsAvailable
                })
                .ToListAsync();

            var result = new PagedResultDto<BookViewDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            // Cache result for 5 minutes
            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));

            // Keep track of cache keys for clearing later
            var keysSet = _cache.GetOrCreate("books_cache_keys", entry =>
            {
                entry.SetSlidingExpiration(TimeSpan.FromHours(1));
                return new HashSet<string>();
            });
            lock (keysSet) { keysSet.Add(cacheKey); }

            return result;
        }

        /// <summary>
        /// Retrieves detailed information about a specific book by its ID.
        /// </summary>
        public async Task<BookViewDto?> GetBookByIdAsync(int id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book == null) return null;

            return _mapper.Map<BookViewDto>(book);
        }

        /// <summary>
        /// Adds a new book to the database (Admin only).
        /// </summary>
        public async Task<BookViewDto> AddBookAsync(BookCreateDto dto)
        {
            var book = _mapper.Map<Book>(dto);

            await _unitOfWork.Books.AddAsync(book);
            await _unitOfWork.CompleteAsync();

            ClearBooksCache();
            return _mapper.Map<BookViewDto>(book);
        }

        /// <summary>
        /// Updates an existing book by ID (Admin only).
        /// </summary>
        public async Task<bool> UpdateBookAsync(int id, BookUpdateDto dto)
        {
            var existingBook = await _unitOfWork.Books.GetByIdAsync(id);
            if (existingBook == null)
                return false;

            _mapper.Map(dto, existingBook);
            _unitOfWork.Books.Update(existingBook);
            await _unitOfWork.CompleteAsync();

            ClearBooksCache();
            return true;
        }

        /// <summary>
        /// Deletes a book from the database by ID (Admin only).
        /// </summary>
        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book == null)
                return false;

            _unitOfWork.Books.Remove(book);
            await _unitOfWork.CompleteAsync();

            ClearBooksCache();
            return true;
        }

        /// <summary>
        /// Clears all cached data related to books.
        /// </summary>
        private void ClearBooksCache()
        {
            if (_cache.TryGetValue("books_cache_keys", out HashSet<string> keysSet))
            {
                List<string> keys;
                lock (keysSet)
                {
                    keys = keysSet.ToList();
                    keysSet.Clear();
                }

                foreach (var key in keys)
                    _cache.Remove(key);
            }
        }
    }
}

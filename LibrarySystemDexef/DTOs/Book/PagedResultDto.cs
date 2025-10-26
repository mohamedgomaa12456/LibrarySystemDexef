namespace LibrarySystemDexef.DTOs.Book
{
    /// <summary>
    /// Represents a paginated response for lists of data.
    /// </summary>
    /// <typeparam name="T">The type of items in the paged result.</typeparam>
    public class PagedResultDto<T>
    {
        /// <summary>
        /// The list of items returned for the current page.
        /// </summary>
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();

        /// <summary>
        /// The total number of items available.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// The current page number.
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// The number of items displayed per page.
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// The total number of pages available.
        /// </summary>
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        /// <summary>
        /// Indicates whether there is a previous page available.
        /// </summary>
        public bool HasPreviousPage => PageNumber > 1;

        /// <summary>
        /// Indicates whether there is a next page available.
        /// </summary>
        public bool HasNextPage => PageNumber < TotalPages;
    }
}

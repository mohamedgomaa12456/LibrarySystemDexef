namespace LibrarySystem.DTOs.BookDtos
{
    /// <summary>
    /// Represents the data returned when viewing book details.
    /// </summary>
    public class BookViewDto
    {
        /// <summary>
        /// Unique identifier for the book.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The title of the book.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// The author of the book.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// The genre or category of the book.
        /// </summary>
        public string? Genre { get; set; }

        /// <summary>
        /// The year the book was published.
        /// </summary>
        public int PublishedYear { get; set; }

        /// <summary>
        /// Indicates whether the book is currently available.
        /// </summary>
        public bool IsAvailable { get; set; }
    }
}

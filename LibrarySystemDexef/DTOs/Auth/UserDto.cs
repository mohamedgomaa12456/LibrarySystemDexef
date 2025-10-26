namespace LibrarySystem.DTOs.AuthDtos
{
    /// <summary>
    /// Represents a simplified user data model used in responses.
    /// </summary>
    public class UserDto
    {
        /// <summary>
        /// Unique identifier for the user.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Email address of the user.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Full name of the user.
        /// </summary>
        public string? FullName { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.DTOs.AuthDtos
{
    /// <summary>
    /// Represents the information required for user registration.
    /// </summary>
    public class RegisterDto
    {
        /// <summary>
        /// User email address used for registration.
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// User password (minimum 6 characters).
        /// </summary>
        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        /// <summary>
        /// Full name of the user (optional).
        /// </summary>
        [MaxLength(150)]
        public string? FullName { get; set; }
    }
}

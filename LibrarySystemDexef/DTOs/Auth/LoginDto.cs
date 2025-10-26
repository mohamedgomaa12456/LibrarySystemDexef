using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.DTOs.AuthDtos
{
    /// <summary>
    /// Represents the user login credentials.
    /// </summary>
    public class LoginDto
    {
        /// <summary>
        /// User email address used for login.
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// User password used for login.
        /// </summary>
        [Required]
        public string Password { get; set; }
    }
}

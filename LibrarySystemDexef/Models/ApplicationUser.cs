using LibrarySystem.Entities;
using Microsoft.AspNetCore.Identity;

namespace LibrarySystemDexef.Models
{
    /// <summary>
    /// Represents an application user in the system.
    /// Inherits from <see cref="IdentityUser"/> to include authentication and authorization features.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        /// <summary>
        /// The full name of the user.
        /// </summary>
        public string? FullName { get; set; }

        /// <summary>
        /// The date and time when the user account was created.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// The collection of books borrowed by this user.
        /// </summary>
        public ICollection<BorrowedBook>? BorrowedBooks { get; set; }
    }
}

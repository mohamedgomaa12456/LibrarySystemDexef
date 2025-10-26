using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibrarySystemDexef.Tests.Helpers
{
    /// <summary>
    /// Provides a helper method for generating JWT tokens for testing purposes.
    /// </summary>
    public static class JwtTestHelper
    {
        /// <summary>
        /// Generates a simple JWT token for integration or unit tests.
        /// </summary>
        /// <param name="userId">The ID of the test user.</param>
        /// <returns>A valid JWT token string for authentication in tests.</returns>
        public static string GenerateTestJwtToken(string userId)
        {
            // Test secret key (same as in appsettings)
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                "qwertyuioppasdfghjkzxcvbbn123!qwertyuioppasdfghjkzxcvbbn123!"
            ));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, "TestUser")
            };

            // Create JWT token for testing
            var token = new JwtSecurityToken(
                issuer: "LibraryApi",
                audience: "LibraryApiUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

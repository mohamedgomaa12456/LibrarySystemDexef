using LibrarySystem.Entities;
using LibrarySystemDexef.Models;
using Microsoft.AspNetCore.Identity;

namespace LibrarySystem.Data
{
    /// <summary>
    /// Responsible for seeding initial roles and admin user into the database.
    /// </summary>
    public static class DataSeeder
    {
        /// <summary>
        /// Seeds default roles ("Admin", "User") and an initial admin account if not existing.
        /// </summary>
        /// <param name="userManager">The user manager service.</param>
        /// <param name="roleManager">The role manager service.</param>
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Ensure required roles exist
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new IdentityRole("User"));

            // Default admin account
            string adminEmail = "admin@email.com";
            string adminPassword = "Admin@123";

            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);

            if (existingAdmin == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, adminPassword);

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}

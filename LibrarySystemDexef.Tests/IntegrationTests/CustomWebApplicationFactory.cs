using LibrarySystem.Data;
using LibrarySystemDexef;
using LibrarySystemDexef.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LibrarySystemDexef.Tests.IntegrationTests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private const string InMemoryDbName = "LibraryTestDb";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // Remove original DbContext
                services.RemoveAll(typeof(DbContextOptions<LibraryDbContext>));

                // Register InMemory database
                services.AddDbContext<LibraryDbContext>(options =>
                {
                    options.UseInMemoryDatabase(InMemoryDbName);
                });

                // Create the database
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
                db.Database.EnsureCreated();
            });
        }

        // Seed + cleanup before each test
        public void SeedTestData(Action<LibraryDbContext> seeder)
        {
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

            // Clean up old data before seeding new
            db.Books.RemoveRange(db.Books);
            db.BorrowedBooks.RemoveRange(db.BorrowedBooks);
            db.SaveChanges();

            seeder(db);
            db.SaveChanges();
        }
    }
}

using FluentAssertions;
using LibrarySystem.Entities;
using LibrarySystemDexef.Models;
using LibrarySystemDexef.Tests.Helpers;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using Xunit;

namespace LibrarySystemDexef.Tests.IntegrationTests
{
    public class BorrowControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory _factory;

        public BorrowControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task BorrowBook_ShouldReturnSuccess_WhenBookIsAvailable()
        {
            // Arrange
            Book book = null!;
            var userId = Guid.NewGuid().ToString();

            _factory.SeedTestData(db =>
            {
                book = new Book { Title = "Integration Test Book", Author = "Test Author", IsAvailable = true };
                db.Books.Add(book);
            });

            var token = JwtTestHelper.GenerateTestJwtToken(userId);
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.PostAsync($"/api/borrow/borrow/{book.Id}", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            content.Should().ContainEquivalentOf("Borrowed successfully");

            // Verify book status in database
            _factory.SeedTestData(db =>
            {
                var updatedBook = db.Books.First(b => b.Id == book.Id);
                updatedBook.IsAvailable.Should().BeFalse();
            });
        }

        [Fact]
        public async Task BorrowBook_ShouldFail_WhenUserAlreadyBorrowedSameBook()
        {
            Book book = null!;
            const string testUserId = "test-user-1";

            _factory.SeedTestData(db =>
            {
                book = new Book { Title = "Duplicate Borrow Test", Author = "Author", IsAvailable = false };
                db.Books.Add(book);
                db.BorrowedBooks.Add(new BorrowedBook
                {
                    UserId = testUserId,
                    BookId = book.Id,
                    BorrowedDate = DateTime.UtcNow
                });
            });

            var token = JwtTestHelper.GenerateTestJwtToken(testUserId);
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.PostAsync($"/api/borrow/borrow/{book.Id}", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var content = await response.Content.ReadAsStringAsync();
            content.Should().ContainEquivalentOf("You have already borrowed this book");
        }
    }
}

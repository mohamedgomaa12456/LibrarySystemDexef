using FluentAssertions;
using LibrarySystemDexef.Models;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace LibrarySystemDexef.Tests.IntegrationTests
{
    public class BooksControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public BooksControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetBooks_ShouldReturnOkAndListOfBooks()
        {
            // Act
            var response = await _client.GetAsync("/api/books");

            // If status 500, show full error details for debugging
            if (response.StatusCode == HttpStatusCode.InternalServerError)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error: {errorContent}");
            }

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var books = await response.Content.ReadFromJsonAsync<List<Book>>();
            books.Should().NotBeNull();
            books.Should().HaveCountGreaterThan(0);
            books.First().Title.Should().Be("C# Basics");
        }
    }
}

using AutoMapper;
using FluentAssertions;
using LibrarySystem.Entities;
using LibrarySystem.Interfaces;
using LibrarySystem.Services;
using LibrarySystemDexef.Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace LibrarySystemDexef.Tests.Services
{
    /// <summary>
    /// Unit tests for BorrowService business logic.
    /// </summary>
    public class BorrowServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IBorrowRepository> _borrowRepoMock;
        private readonly Mock<IBookRepository> _bookRepoMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly BorrowService _borrowService;

        public BorrowServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _borrowRepoMock = new Mock<IBorrowRepository>();
            _bookRepoMock = new Mock<IBookRepository>();
            _mapperMock = new Mock<IMapper>();

            _unitOfWorkMock.Setup(u => u.Borrows).Returns(_borrowRepoMock.Object);
            _unitOfWorkMock.Setup(u => u.Books).Returns(_bookRepoMock.Object);

            _borrowService = new BorrowService(_unitOfWorkMock.Object, _mapperMock.Object);
        }

        /// <summary>
        /// Should return a message if the user already has an active borrow for the same book.
        /// </summary>
        [Fact]
        public async Task BorrowBookAsync_WhenUserAlreadyHasActiveBorrow_ShouldReturnAlreadyBorrowedMessage_AndNotModifyData()
        {
            // Arrange
            string userId = "user-1";
            int bookId = 42;

            var activeBorrow = new BorrowedBook
            {
                Id = 100,
                BookId = bookId,
                UserId = userId,
                BorrowedDate = DateTime.UtcNow.AddDays(-2),
                ReturnDate = null
            };

            _borrowRepoMock
                .Setup(r => r.GetActiveBorrowAsync(userId, bookId))
                .ReturnsAsync(activeBorrow);

            _bookRepoMock
                .Setup(r => r.GetByIdAsync(bookId))
                .ReturnsAsync(new Book { Id = bookId, Title = "Test", IsAvailable = false });

            // Act
            var result = await _borrowService.BorrowBookAsync(userId, bookId);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().ContainEquivalentOf("already borrowed");
            _borrowRepoMock.Verify(r => r.AddAsync(It.IsAny<BorrowedBook>()), Times.Never);
            _bookRepoMock.Verify(r => r.Update(It.IsAny<Book>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Never);
            _borrowRepoMock.Verify(r => r.GetActiveBorrowAsync(userId, bookId), Times.Once);
        }

        /// <summary>
        /// Should successfully borrow a book and mark it as unavailable.
        /// </summary>
        [Fact]
        public async Task BorrowBookAsync_WhenBookIsAvailable_ShouldSetUnavailable_AndSaveChanges()
        {
            // Arrange
            string userId = "user-1";
            int bookId = 50;

            var availableBook = new Book { Id = bookId, Title = "Clean Code", IsAvailable = true };

            _borrowRepoMock.Setup(r => r.GetActiveBorrowAsync(userId, bookId)).ReturnsAsync((BorrowedBook?)null);
            _bookRepoMock.Setup(r => r.GetByIdAsync(bookId)).ReturnsAsync(availableBook);

            // Act
            var result = await _borrowService.BorrowBookAsync(userId, bookId);

            // Assert
            result.Should().ContainEquivalentOf("borrowed successfully");
            availableBook.IsAvailable.Should().BeFalse();

            _bookRepoMock.Verify(r => r.Update(It.Is<Book>(b => b.Id == bookId && b.IsAvailable == false)), Times.Once);
            _borrowRepoMock.Verify(r => r.AddAsync(It.IsAny<BorrowedBook>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);
        }

        /// <summary>
        /// Should return a success message if the book is returned within 14 days.
        /// </summary>
        [Fact]
        public async Task ReturnBookAsync_WhenReturnedWithin14Days_ShouldReturnSuccessMessage()
        {
            // Arrange
            string userId = "user-1";
            int bookId = 70;

            var borrow = new BorrowedBook
            {
                Id = 1,
                BookId = bookId,
                UserId = userId,
                BorrowedDate = DateTime.UtcNow.AddDays(-10),
                ReturnDate = null
            };

            var book = new Book { Id = bookId, IsAvailable = false };

            _borrowRepoMock.Setup(r => r.GetActiveBorrowAsync(userId, bookId)).ReturnsAsync(borrow);
            _bookRepoMock.Setup(r => r.GetByIdAsync(bookId)).ReturnsAsync(book);

            // Act
            var (success, message) = await _borrowService.ReturnBookAsync(userId, bookId);

            // Assert
            success.Should().BeTrue();
            message.Should().ContainEquivalentOf("on time");
            borrow.ReturnDate.Should().NotBeNull();
            book.IsAvailable.Should().BeTrue();

            _bookRepoMock.Verify(r => r.Update(It.Is<Book>(b => b.Id == bookId && b.IsAvailable)), Times.Once);
            _borrowRepoMock.Verify(r => r.Update(It.IsAny<BorrowedBook>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);
        }

        /// <summary>
        /// Should return a late message if the book is returned after more than 14 days.
        /// </summary>
        [Fact]
        public async Task ReturnBookAsync_WhenReturnedAfter14Days_ShouldReturnLateMessage()
        {
            // Arrange
            string userId = "user-1";
            int bookId = 71;

            var borrow = new BorrowedBook
            {
                Id = 2,
                BookId = bookId,
                UserId = userId,
                BorrowedDate = DateTime.UtcNow.AddDays(-20),
                ReturnDate = null
            };

            var book = new Book { Id = bookId, IsAvailable = false };

            _borrowRepoMock.Setup(r => r.GetActiveBorrowAsync(userId, bookId)).ReturnsAsync(borrow);
            _bookRepoMock.Setup(r => r.GetByIdAsync(bookId)).ReturnsAsync(book);

            // Act
            var (success, message) = await _borrowService.ReturnBookAsync(userId, bookId);

            // Assert
            success.Should().BeTrue();
            message.Should().ContainEquivalentOf("late");
            borrow.ReturnDate.Should().NotBeNull();
            book.IsAvailable.Should().BeTrue();

            _bookRepoMock.Verify(r => r.Update(It.Is<Book>(b => b.Id == bookId && b.IsAvailable)), Times.Once);
            _borrowRepoMock.Verify(r => r.Update(It.IsAny<BorrowedBook>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);
        }
    }
}

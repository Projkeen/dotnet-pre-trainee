using LibraryManagementAPIwithEFCore.Controllers;
using LibraryManagementAPIwithEFCore.Models;
using LibraryManagementAPIwithEFCore.Requests;
using LibraryManagementAPIwithEFCore.Responses;
using LibraryManagementAPIwithEFCore.Tests.TestDoubles;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPIwithEFCore.Tests.Services
{
    public class LibraryBusinessRuleTests
    {
        [Fact]
        public async Task CreateAsync_ReturnsFailure_WhenAuthorDoesNotExist()
        {           
            var authorRepository = new FakeAuthorRepository();
            var bookRepository = new FakeBookRepository();
            var controller = new BooksController(bookRepository, authorRepository);

            var request = new CreateBookRequest
            {
                Title = "1984",
                PublishedYear = 1949,
                AuthorId = 9999
            };
            
            var result = await controller.CreateBook(request);
            
            Assert.IsType<BadRequestResult>(result);
            Assert.Empty(bookRepository.CreatedBooks);
        }

        [Fact]
        public async Task CreateAsync_CreatesBook_WhenAuthorExists()
        {            
            var authorRepository = new FakeAuthorRepository();
            var bookRepository = new FakeBookRepository();
            var author = new Author
            {
                Id = 1,
                Name = "George Orwell",
                DateOfBirth = new DateTime(1903, 6, 25)
            };
            authorRepository.Authors.Add(author);
            var controller = new BooksController(bookRepository, authorRepository);

            var request = new CreateBookRequest
            {
                Title = "1984",
                PublishedYear = 1949,
                AuthorId = 1
            };
           
            var result = await controller.CreateBook(request);
            
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var response = Assert.IsType<BookResponse>(createdResult.Value);
            Assert.Equal(1, response.AuthorId);
            Assert.Equal("1984", response.Title);
            Assert.Single(bookRepository.CreatedBooks);
            Assert.Equal(1, bookRepository.CreatedBooks[0].AuthorId);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsHasBooks_WhenAuthorHasRelatedBooks()
        {            
            var authorRepository = new FakeAuthorRepository();
            var bookRepository = new FakeBookRepository();
            var author = new Author
            {
                Id = 2,
                Name = "J.R.R. Tolkien",
                DateOfBirth = new DateTime(1892, 1, 3)
            };
            authorRepository.Authors.Add(author);
            authorRepository.BooksAuthorIds.Add(2);
            var controller = new AuthorsController(authorRepository, bookRepository);
            
            var result = await controller.DeleteAuthor(2);
            
            var conflictResult = Assert.IsType<ConflictObjectResult>(result);
            Assert.IsType<ProblemDetails>(conflictResult.Value);
            Assert.Single(authorRepository.Authors);
            Assert.Equal(2, authorRepository.Authors[0].Id);
        }

        [Fact]
        public async Task DeleteAsync_DeletesAuthor_WhenAuthorHasNoBooks()
        {            
            var authorRepository = new FakeAuthorRepository();
            var bookRepository = new FakeBookRepository();
            var author = new Author
            {
                Id = 3,
                Name = "Robert C. Martin",
                DateOfBirth = new DateTime(1952, 12, 5)
            };
            authorRepository.Authors.Add(author);
            var controller = new AuthorsController(authorRepository, bookRepository);
            
            var result = await controller.DeleteAuthor(3);
            
            Assert.IsType<NoContentResult>(result);
            Assert.Empty(authorRepository.Authors);
        }

        [Fact]
        public async Task DeleteAsync_DeletesAuthor_WhenAuthorDoesNotExist()
        {            
            var authorRepository = new FakeAuthorRepository();
            var bookRepository = new FakeBookRepository();
            var controller = new AuthorsController(authorRepository, bookRepository);
            
            var result = await controller.DeleteAuthor(9999);
            
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}

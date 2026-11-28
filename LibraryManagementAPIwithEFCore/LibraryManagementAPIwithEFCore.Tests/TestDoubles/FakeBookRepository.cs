using LibraryManagementAPIwithEFCore.Models;
using LibraryManagementAPIwithEFCore.Requests;
using LibraryManagementAPIwithEFCore.Responses;
using LibraryManagementAPIwithEFCore.Services;

namespace LibraryManagementAPIwithEFCore.Tests.TestDoubles
{
    public class FakeBookRepository : IBookService
    {
        public List<Book> CreatedBooks { get; } = new();
                  
        public Task<BookResponse> CreateBookAsync(CreateBookRequest request)
        {
            int nextId = 1;

            foreach (var bookExist in CreatedBooks)
            {
                if (bookExist.Id >= nextId)
                {
                    nextId = bookExist.Id + 1;
                }
            }

            var book = new Book
            {
                Id = nextId,
                Title = request.Title,
                PublishedYear = request.PublishedYear,
                AuthorId = request.AuthorId
            };

            CreatedBooks.Add(book);

            var response = new BookResponse
            {
                Id = book.Id,
                Title = book.Title,
                PublishedYear = book.PublishedYear,
                AuthorId = book.AuthorId
            };

            return Task.FromResult(response);
        }

        public Task<bool> DeleteBookAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<BookResponse>> GetAllAsync(string searchByTitle, int? authorId = null, int? publishedYear = null)
        {
            throw new NotImplementedException();
        }

        public Task<BookResponse> GetBookByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<BookResponse>> GetPublishedAfter2015Async()
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateBookAsync(UpdateBookRequest updateBookRequest, int id)
        {
            throw new NotImplementedException();
        }
        public Task<bool> CheckBookByAuthorAsync(int authorId)
        {
            throw new NotImplementedException();
        }
    }
}

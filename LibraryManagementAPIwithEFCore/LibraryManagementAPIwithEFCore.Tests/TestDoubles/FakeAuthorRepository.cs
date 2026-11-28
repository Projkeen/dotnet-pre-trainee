using LibraryManagementAPIwithEFCore.Models;
using LibraryManagementAPIwithEFCore.Requests;
using LibraryManagementAPIwithEFCore.Responses;
using LibraryManagementAPIwithEFCore.Services;

namespace LibraryManagementAPIwithEFCore.Tests.TestDoubles
{
    public class FakeAuthorRepository : IAuthorService
    {
        public List<Author> Authors { get; } = new();
        public List<int> BooksAuthorIds { get; } = new();

        public Task<bool> CheckAuthorExistingAsync(int id)
        {
            foreach (var author in Authors)
            {
                if (author.Id == id)
                {
                    return Task.FromResult(true);                    
                }
            }
            return Task.FromResult(false);
        }

        public Task<bool> DeleteAuthorAsync(int id)
        {
            foreach (var author in Authors)
            {
                if (author.Id == id)
                {
                    Authors.Remove(author);
                    return Task.FromResult(true);
                }
            }
            return Task.FromResult(false);           
        }

        public Task<bool> CheckBookByAuthorAsync(int id)
        {
            foreach (var bookAuthorId in BooksAuthorIds)
            {
                if (bookAuthorId == id)
                {
                    return Task.FromResult(false);
                }
            }
            return Task.FromResult(true);
        }

        public Task<IEnumerable<AuthorResponse>> GetAllAsync(string? searchByName)
        {
            throw new NotImplementedException();
        }

        public Task<AuthorResponse> GetAuthorByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAuthorAsync(UpdateAuthorRequest updateAuthorRequest, int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<AuthorResponse>> GetBookCountByAuthorAsync()
        {
            throw new NotImplementedException();
        }

        public Task<AuthorResponse> CreateAuthorAsync(CreateAuthorRequest createAuthorRequest)
        {
            throw new NotImplementedException();
        }

        public bool CheckNotInFuture(DateTime dateTime)
        {
            throw new NotImplementedException();
        }
       
    }
}

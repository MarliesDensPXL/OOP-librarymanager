using LibraryManager.Application.Results;

namespace LibraryManager.Application.Abstractions
{
    public interface IBookApiClient
    {
        Task<BookResult> GetBookByIsbnAsync(string isbn);
    }
}
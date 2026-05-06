using LibraryManager.Domain.Results;

namespace LibraryManager.Domain.Abstractions
{
    public interface IBookApiClient
    {
        Task<BookResult> GetBookByIsbnAsync(string isbn);
    }
}
using LibraryManager.Application.Abstractions;
using LibraryManager.Domain.Common;
using LibraryManager.Domain.Contracts;
using LibraryManager.Domain.Entities;

namespace LibraryManager.Application.Services
{
    public class LibraryService 
    {
        private readonly ILibraryItemRepository _itemRepository;
        private readonly IBookApiClient _bookApiClient;

        public LibraryService(ILibraryItemRepository itemRepository, IBookApiClient bookApiClient)
        {
            _itemRepository = itemRepository;
            _bookApiClient = bookApiClient;
        }

        public void AddItem(LibraryItem item)
        {
            _itemRepository.Add(item);
        }

        public async Task<Book> CreateBookFromOpenLibraryAsync(string isbn, string location)
        {
            var result = await _bookApiClient.GetBookByIsbnAsync(isbn);

            return new Book
            {
                Title = result.Title,
                Author = result.Authors,
                Genre = result.Genre,
                Year = result.Year ?? 0,
                Isbn = result.ISBN ?? isbn,
                Location = location
            };
        }

        public IEnumerable<LibraryItem> GetAllItems()
        {
            return _itemRepository.GetAll();
        }

        public LibraryItem GetItemById(Guid id)
        {
            return _itemRepository.GetById(id);
        }

        public void UpdateItem(LibraryItem updatedItem)
        {
            _itemRepository.Update(updatedItem);
        }

        public void RemoveItem(Guid id)
        {
            _itemRepository.Remove(id);
        }

        public void LoanItem(Guid itemId, Member member, DateTime startDate)
        {
            var item = _itemRepository.GetById(itemId);

            if (item is not ILoanable loanable)
                throw new InvalidOperationException($"Item '{item.Title}' is not loanable.");

            if (!loanable.IsAvailable)
                throw new InvalidOperationException($"Item '{item.Title}' is not available.");

            if (item is Book book)
                book.LoanTo(member, startDate);

            _itemRepository.Update(item);
        }

        public void ReturnItem(Guid itemId)
        {
            var item = _itemRepository.GetById(itemId);

            if (item is Book book)
                book.Return();
            else
                throw new InvalidOperationException($"Item '{item.Title}' does not support return.");

            _itemRepository.Update(item);
        }
    }
}
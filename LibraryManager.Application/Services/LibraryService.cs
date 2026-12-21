using LibraryManager.Application.Abstractions;
using LibraryManager.Domain.Common;
using LibraryManager.Domain.Entities;
using LibraryManager.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Application.Services
{
    public class LibraryService
    {
        private readonly ILibraryItemRepository _libraryItemRepository;
        private readonly IBookApiClient _bookApiClient;

        public LibraryService(ILibraryItemRepository libraryItemRepository, IBookApiClient bookApiClient)
        {
            _libraryItemRepository = libraryItemRepository;
            _bookApiClient = bookApiClient;
        }

        public async Task<Book> CreateBookFromOpenLibraryAsync(string isbn, string location)
        {
            BookResult result = await _bookApiClient.GetBookByIsbnAsync(isbn);
            Book newBook = new Book(result, location);
            _libraryItemRepository.Add(newBook);
            return newBook;
        }

        public IEnumerable<LibraryItem> GetAllItems()
        {
            return _libraryItemRepository.GetAll();
        }

        public void AddItem(LibraryItem item)
        {
            _libraryItemRepository.Add(item);
        }

        public void UpdateItem(LibraryItem item)
        {
            _libraryItemRepository.Update(item);
        }

        public void LoanItem(Guid itemId, Member member, DateTime startDate)
        {
            LibraryItem item = _libraryItemRepository.GetById(itemId);
            if (item is ILoanable loanableItem && loanableItem.IsAvailable) // nieuwe variabele 'loanableItem' aanmaken die de juiste methodes (zoals LoanTo) en properties (zoals IsAvailable kan aanroepen
            {
                loanableItem.LoanTo(member, startDate);
                _libraryItemRepository.Update(item); // item = loanableItem (polymorfisme)
            }
            else
            {
                throw new InvalidOperationException("Item kan niet worden uitgeleend.");
            }
            // nog geen try-catch nodig -> keynotfoundexception opvangen in WPF-laag
        }

        public void ReturnItem(Guid itemId)
        {
            LibraryItem item = _libraryItemRepository.GetById(itemId);
            if (item is ILoanable loanedItem && loanedItem.IsAvailable == false)
            {
                loanedItem.Return();
                _libraryItemRepository.Update(item);
            }
            else
            {
                throw new InvalidOperationException("Item kan niet worden teruggebracht.");
            }

        }
    }
}

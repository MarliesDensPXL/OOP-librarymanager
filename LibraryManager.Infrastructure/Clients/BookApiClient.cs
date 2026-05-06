using LibraryManager.Domain.Abstractions;
using LibraryManager.Domain.Results;
using LibraryManager.Infrastructure.Clients.Models;
using System.Net.Http.Json;
using System.Linq;
using System.Text.Json;

namespace LibraryManager.Infrastructure.Clients
{
    public class BookApiClient 
    {


        private BookResult MapToBookResult(string isbn, OpenLibraryBookDto openLibraryBook)
        {
            return new BookResult
            {
                Title = openLibraryBook.Title,
                Authors = openLibraryBook.Authors != null && openLibraryBook.Authors.Any()
                                ? string.Join(", ", openLibraryBook.Authors.Select(a => a.Name ?? "Unknown"))
                                : string.Empty,
                Genre = openLibraryBook.Subjects != null && openLibraryBook.Subjects.Any()
                                ? openLibraryBook.Subjects.First().Name
                                : string.Empty,
                Year = openLibraryBook.PublishDate != null
                                ? ExtractYear(openLibraryBook.PublishDate)
                                : null,
                ISBN = isbn
            };
        }

        private int? ExtractYear(string publishDate)
        {
            if (string.IsNullOrWhiteSpace(publishDate))
                return null;

            var yearString = new string(publishDate.Where(char.IsDigit).ToArray());

            if (yearString.Length >= 4 && int.TryParse(yearString.Substring(0, 4), out var year))
            {
                return year;
            }

            return null;
        }
    }
}


using LibraryManager.Domain.Results;
using LibraryManager.Infrastructure.Clients.Models;
using System.Net.Http.Json;
using System.Linq;
using System.Text.Json;
using LibraryManager.Application.Abstractions;

namespace LibraryManager.Infrastructure.Clients
{
    public class BookApiClient : IBookApiClient
    {

        private static readonly HttpClient client = new HttpClient();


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

        public async Task<BookResult> GetBookByIsbnAsync(string isbn)
        {
            try
            {
                string key = $"ISBN:{new string(isbn.Where(c => char.IsDigit(c)).ToArray())}";

                Dictionary<string, OpenLibraryBookDto>? dict =
                    await client.GetFromJsonAsync<Dictionary<string, OpenLibraryBookDto>>($"https://openlibrary.org/api/books?bibkeys={key}&format=json&jscmd=data");
                if (dict is null) // controleren of er iets wordt opgehaald.
                {
                    throw new InvalidOperationException("De API gaf geen geldige boekgegevens terug.");
                }

                if (!dict.TryGetValue(key, out OpenLibraryBookDto result)) // controleren of er een boek met dit isbn-nummer gevonden is
                {
                    throw new KeyNotFoundException($"Geen boek gevonden met ISBN {isbn}");
                }

                return MapToBookResult(isbn, result);
            }

            catch (HttpRequestException ex) 
            {
                throw new InvalidOperationException("Geen internet", ex); // oorspronkelijke fout mee doorgeven voor debugging.
            }
            catch (NotSupportedException ex)
            {
                throw new InvalidOperationException("Inhoud response foutief", ex);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("Ongeldig Json-formaat", ex);
            }

        }
    }
}

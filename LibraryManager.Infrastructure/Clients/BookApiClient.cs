using LibraryManager.Application.Abstractions;
using LibraryManager.Application.Results;
using LibraryManager.Infrastructure.Clients.Models;
using System.Net.Http.Json;
using System.Linq;
using System.Text.Json;

namespace LibraryManager.Infrastructure.Clients
{
    public class BookApiClient : IBookApiClient
    {
        private readonly HttpClient _client;

        public BookApiClient(HttpClient client)
        {
            _client = client;
        }

        public async Task<BookResult> GetBookByIsbnAsync(string isbn)
        {
            string key = $"ISBN:{new string(isbn.Where(c => char.IsDigit(c)).ToArray())}";

            //TODO: Call the Open Library API to get book details by ISBN
            //Example API call: https://openlibrary.org/api/books?bibkeys=ISBN:0451526538&format=json&jscmd=data
            var response = await _client.GetAsync($"https://openlibrary.org/api/books?bibkeys={key}&format=json&jscmd=data");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            string content = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<Dictionary<string, OpenLibraryBookDto>>(content, new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });

            
            if (result == null || !result.ContainsKey(key) || result[key] == null)
            {
                return null;
            }

            return MapToBookResult(isbn, result[key]);
        }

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

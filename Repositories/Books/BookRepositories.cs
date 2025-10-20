using BookAPI.DTOs.Books;
using BookAPI.Interfaces.Books;

namespace BookAPI.Repositories.Books
{
    public class BookRepositories : IBookRepositories
    {
        private readonly HttpClient _httpClient;

        public BookRepositories(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<IEnumerable<BookResponse>> GetBooksAsync(string keyword)
        {
            var apiUrl = $"https://api.itbook.store/1.0/search/{keyword}";
            var result = await _httpClient.GetFromJsonAsync<ItBookApiResponse>(apiUrl);

            if (result == null || result.Error != "0")
            {
                return Enumerable.Empty<BookResponse>();
            }

            return result.Books.OrderBy(B => B.Title);
        }

        private class ItBookApiResponse
        {
            public string Error { get; set; } = string.Empty;
            public int Total { get; set; }

            public int Page { get; set; }

            public List<BookResponse> Books { get; set; } = new List<BookResponse>();
        }
    }
}

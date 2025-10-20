using BookAPI.DTOs.Books;

namespace BookAPI.Interfaces.Books
{
    public interface IBookRepositories
    {
        Task<IEnumerable<BookResponse>> GetBooksAsync(string keyword);
    }
}

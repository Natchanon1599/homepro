using BookAPI.Models.Actions;

namespace BookAPI.Interfaces.Actions
{
    public interface ILikeRepositories
    {
        Task AddLikeAsync(Like like);
        Task<List<Like>> GetLikesByUserAsync(string userId);

        Task<bool> RemoveLikeAsync(string userId, string isbn13);

    }
}

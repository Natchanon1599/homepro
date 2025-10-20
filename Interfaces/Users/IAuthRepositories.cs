using BookAPI.Models.Users;

namespace BookAPI.Interfaces.Users
{
    public interface IAuthRepositories
    {
        Task<bool> UserExistingAsync(string username);
        Task<User> RegisterAsync(User user);
        Task<User?> GetUserByUsernameAsync(string username);
    }
}

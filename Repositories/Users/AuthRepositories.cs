using BookAPI.Data;
using BookAPI.Interfaces.Users;
using BookAPI.Models.Users;
using MongoDB.Driver;


namespace BookAPI.Repositories.Users
{
    public class AuthRepositories : IAuthRepositories
    {
        private readonly MongoDbContext _context;

        public AuthRepositories(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<bool> UserExistingAsync(string username)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Username, username);
            var count = await _context.Users.CountDocumentsAsync(filter);
            return count > 0;
        }
        public async Task<User> RegisterAsync(User user)
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
            await _context.Users.InsertOneAsync(user);
            return user;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Username, username);
            return await _context.Users.Find(filter).FirstOrDefaultAsync();

        }
    }
}
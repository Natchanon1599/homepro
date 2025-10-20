using BookAPI.Models.Actions;
using MongoDB.Driver;
using BookAPI.Interfaces.Actions;
using BookAPI.Data;


namespace BookAPI.Repositories.Actions
{
    public class LikeRepositories : ILikeRepositories
    {
        private readonly MongoDbContext _context;

        public LikeRepositories(MongoDbContext context)
        {
            _context = context;
        }   
        public async Task AddLikeAsync(Like like)
        {
            await _context.Likes.InsertOneAsync(like);
        }
        public async Task<List<Like>> GetLikesByUserAsync(string userId)
        {
            var filter = Builders<Like>.Filter.Eq(like => like.UserId, userId);
            return await _context.Likes.Find(filter).ToListAsync();
        }
        public async Task<bool> RemoveLikeAsync(string userId, string isbn13)
        {
            var filter = Builders<Like>.Filter.Eq(like => like.UserId, userId) &
                         Builders<Like>.Filter.Eq(like => like.Isbn13, isbn13);
            var result = await _context.Likes.DeleteOneAsync(filter);
            return result.DeletedCount > 0;
        }
    }
}

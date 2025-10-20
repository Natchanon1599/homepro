using BookAPI.Models.Actions;
using BookAPI.Models.Users;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace BookAPI.Data
{

        public class MongoDbSettings
        {
            public string ConnectionString { get; set; } = null!;
            public string DatabaseName { get; set; } = null!;
        }

    public class MongoDbContext
    {
        private readonly IMongoDatabase _db;

        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            var mongoClient = new MongoClient(settings.Value.ConnectionString);
            _db = mongoClient.GetDatabase(settings.Value.DatabaseName);
        }

        public IMongoCollection<User> Users => _db.GetCollection<User>("users");
        public IMongoCollection<Like> Likes => _db.GetCollection<Like>("likes");
    }

}

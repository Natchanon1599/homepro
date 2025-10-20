using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace BookAPI.Models.Users
{
    public class User
    {
        [BsonId, BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; } 

        [BsonElement("username")]
        public string Username { get; set; } = string.Empty;

        [BsonElement("passwordHash")]
        public string PasswordHash { get; set; } = string.Empty;
        [BsonElement("fullName")]
        public string FullName { get; set; } = string.Empty;
    }
}

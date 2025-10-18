using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GovAuto.Models
{
    public class User
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("email")]
        public string Email { get; set; }
        [BsonElement("Role")]
        public Roles Role { get; set; } = Roles.User;



        [BsonElement("profile")]
        public UserProfile Profile { get; set; } = new();

        [BsonElement("isProfileComplete")]
        public bool IsProfileComplete { get; set; } = false;
    }

    public class UserProfile
    {
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public DateTime? BirthDate { get; set; }
    }

    public enum Roles
    {
        Admin,
        User
    }
}

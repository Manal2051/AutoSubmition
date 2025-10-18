using GovAuto.Models;
using GovAuto.Repositories.Interfaces;
using MongoDB.Driver;

namespace GovAuto.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _collection;

        public UserRepository(IMongoDatabase db)
        {
            _collection = db.GetCollection<User>("users");
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _collection.Find(x => x.Email == email.ToLower()).FirstOrDefaultAsync();
        }

        public async Task<User> CreateAsync(User user)
        {
            await _collection.InsertOneAsync(user);
            return user;
        }

        public async Task<(User user, bool isNew)> UpsertOnLoginAsync(string email)
        {
            var existing = await GetByEmailAsync(email);
            if (existing != null)
                return (existing, false);

            var newUser = new User
            {
                Email = email.ToLower(),
                IsProfileComplete = false
            };

            await CreateAsync(newUser);
            return (newUser, true);
        }

        public async Task UpdateAsync(User user) // ✅ التنفيذ الجديد
        {
            var filter = Builders<User>.Filter.Eq(x => x.Id, user.Id);
            await _collection.ReplaceOneAsync(filter, user);
        }
    }
}

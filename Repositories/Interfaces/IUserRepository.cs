using GovAuto.Models;

namespace GovAuto.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User> CreateAsync(User user);
        Task<(User user, bool isNew)> UpsertOnLoginAsync(string email);
        Task UpdateAsync(User user); // ✅ أضفنا دي
    }
}

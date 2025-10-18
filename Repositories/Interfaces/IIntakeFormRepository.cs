using GovAuto.Models;
using MongoDB.Bson;

namespace GovAuto.Repositories.Interfaces
{// In Repositories/Interfaces/IIntakeFormRepository.cs
   

    public interface IIntakeFormRepository
    {
        Task<IntakeForm> GetByIdAsync(string formid);
        Task<IntakeForm?> GetByUserIdAsync(ObjectId userId);
        Task AddAsync(IntakeForm form);
        Task UpdateAsync(IntakeForm form);

        Task<IEnumerable<IntakeForm>> GetFormsByStatusAsync(FormStatus status);
      
    }
}

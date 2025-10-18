using GovAuto.Models;
using GovAuto.Repositories.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;


namespace GovAuto.Repositories.Implementations
{
    public class IntakeFormRepository: IIntakeFormRepository
    {
        private readonly IMongoCollection<IntakeForm> _forms;

        public IntakeFormRepository(IMongoDatabase context)
        {
            _forms = context.GetCollection<IntakeForm>("intakeforms");
        }

        public async Task<IEnumerable<IntakeForm>> GetFormsByStatusAsync(FormStatus status)
        {
            return await _forms.Find(f => f.Status == status).ToListAsync();
        }

        public async Task<IntakeForm?> GetByUserIdAsync(ObjectId userId)
        {
            return await _forms.Find(f => f.UserId.Equals (userId)).FirstOrDefaultAsync();
        }

        public async Task AddAsync(IntakeForm form)
        {
            await _forms.InsertOneAsync(form);
        }

        public async Task UpdateAsync(IntakeForm form)
        {
            // Use ReplaceOneAsync to update the entire document.
            // The filter ensures we only update the correct document.
            var filter = Builders<IntakeForm>.Filter.Eq(f => f.Id, form.Id);
            await _forms.ReplaceOneAsync(filter, form);
        }

             public async Task<IntakeForm?> GetByIdAsync(string formId)
             {
           
            return await _forms.Find(f => f.Id == formId).FirstOrDefaultAsync();
             }
    
    }
}

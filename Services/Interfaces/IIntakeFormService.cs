namespace GovAuto.Services.Interfaces
{// In Services/Interfaces/IIntakeFormService.cs
    using GovAuto.Models;

    public interface IIntakeFormService
    {
        Task<IntakeForm> GetOrCreateFormForUserAsync(string userEmail);
        Task<bool> SaveDraftAsync(string userEmail, IntakeFormData data);
        Task<bool> SubmitFormAsync(string userEmail);

        Task<IntakeForm> GetByIdAsync(string id);
    }
}

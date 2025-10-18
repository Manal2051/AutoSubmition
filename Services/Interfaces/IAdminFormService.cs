using GovAuto.Models;

namespace GovAuto.Services.Interfaces
{
    public interface IAdminFormService
    {
        Task<IEnumerable<IntakeForm>> GetFormsByStatusAsync(FormStatus status);
        Task<bool> ApproveFormAsync(string formId, string adminEmail, string? notes = null);
        Task<bool> RejectFormAsync(string formId, string adminEmail, string? notes = null);

        Task<bool> EditFormAsync(string formId, IntakeFormData updatedData, string adminEmail);

        //Task<bool> ApproveFormAsync(string formId, string adminEmail);
        //Task<bool> RejectFormAsync(string formId, string adminEmail, string notes);
    }
}

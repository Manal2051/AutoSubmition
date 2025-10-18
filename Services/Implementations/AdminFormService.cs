using GovAuto.Models;
using GovAuto.Services.Interfaces;
using GovAuto.UOW;

namespace GovAuto.Services.Implementations
{
    public class AdminFormService : IAdminFormService
    {
        private readonly IUnitOfWork _uow;

        public AdminFormService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<IntakeForm>> GetFormsByStatusAsync(FormStatus status)
        {
            return await _uow.IntakeForms.GetFormsByStatusAsync(status);
        }

        public async Task<bool> ApproveFormAsync(string formId, string adminEmail, string? notes = null)
        {
            var form = await _uow.IntakeForms.GetByIdAsync(formId);
            if (form == null)
                throw new Exception("Form not found.");

            form.Status = FormStatus.Approved;
            form.AdminNotes = notes ?? $"Approved by {adminEmail} on {DateTime.UtcNow}.";
            form.UpdatedAt = DateTime.UtcNow;

            await _uow.IntakeForms.UpdateAsync(form);
            await _uow.CommitAsync();

            return true;
        }

        public async Task<bool> RejectFormAsync(string formId, string adminEmail, string? notes = null)
        {

            var form = await _uow.IntakeForms.GetByIdAsync(formId);
            if (form == null)
                throw new Exception("Form not found.");

            form.Status = FormStatus.Rejected;
            form.AdminNotes = notes ?? $"Rejected by {adminEmail} on {DateTime.UtcNow}.";
            form.UpdatedAt = DateTime.UtcNow;

            await _uow.IntakeForms.UpdateAsync(form);
            await _uow.CommitAsync();

            return true;
        }

        // ✅ New: Admin can edit form data
        public async Task<bool> EditFormAsync(string formId, IntakeFormData updatedData, string adminEmail)
        {
            var form = await _uow.IntakeForms.GetByIdAsync(formId);
            if (form == null)
                throw new Exception("Form not found.");

            // update data and log
            form.Data = updatedData;
            form.AdminNotes = $"Last edited by {adminEmail} on {DateTime.UtcNow}";
            form.UpdatedAt = DateTime.UtcNow;

            await _uow.IntakeForms.UpdateAsync(form);
            await _uow.CommitAsync();
            return true;
        }
    }
}

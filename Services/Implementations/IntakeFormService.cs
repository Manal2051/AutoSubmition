using GovAuto.Models;
using GovAuto.Services.Interfaces;
using GovAuto.UOW;

namespace GovAuto.Services.Implementations
{
    public class IntakeFormService : IIntakeFormService
    {
        private readonly IUnitOfWork _uow;

        public IntakeFormService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // ✅ Get form by Id
        public async Task<IntakeForm> GetByIdAsync(string id)
        {
            var form = await _uow.IntakeForms.GetByIdAsync(id);
            if (form == null)
                throw new Exception("Form not found.");

            return form;
        }


        public async Task<IntakeForm> GetOrCreateFormForUserAsync(string userEmail)
        {
            // 1. Find the user by email
            var user = await _uow.Users.GetByEmailAsync(userEmail);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            // FIX 1: Use the correct user ID (user.Id) instead of the email string
            var form = await _uow.IntakeForms.GetByUserIdAsync(user.Id);

            // 3. If no form exists, create a new one with the correct user ID
            if (form == null)
            {
                // FIX 1: Set the UserId to the actual user's ID
                form = new IntakeForm { UserId = user.Id };
                await _uow.IntakeForms.AddAsync(form);
                await _uow.CommitAsync();
            }

            return form;
        }

        public async Task<bool> SaveDraftAsync(string userEmail, IntakeFormData data)
        {
            // Get the form, which also creates it if it doesn't exist
            var form = await GetOrCreateFormForUserAsync(userEmail);

            // Update the form's data and timestamp
            form.Data = data;
            form.UpdatedAt = DateTime.UtcNow;

            // Save the changes to the database
            await _uow.IntakeForms.UpdateAsync(form);

            // FIX 2: Separate the commit from the return statement
            await _uow.CommitAsync();
            return true; // Return true to indicate success
        }

        public async Task<bool> SubmitFormAsync(string userEmail)
        {
            var form = await GetOrCreateFormForUserAsync(userEmail);

            // Business Rule: Don't allow re-submitting a completed form
            if (form.Status != FormStatus.Draft)
            {
                throw new InvalidOperationException("This form has already been submitted.");
            }

            form.Status = FormStatus.SubmittedForReview; // Change the status
            form.UpdatedAt = DateTime.UtcNow;

            await _uow.IntakeForms.UpdateAsync(form);
           
                await _uow.CommitAsync();
            return true;
        }
    }
}
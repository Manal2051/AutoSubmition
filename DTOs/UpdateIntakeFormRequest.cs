using GovAuto.Models;

namespace GovAuto.DTOs
{

    public class UpdateIntakeFormRequest
    {
        // This contains all the form fields the user can edit.
        public IntakeFormData Data { get; set; }
    }
}

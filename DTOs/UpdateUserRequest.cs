namespace GovAuto.DTOs
{
    public class UpdateUserRequest
    {
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public DateTime? BirthDate { get; set; }
    }
}

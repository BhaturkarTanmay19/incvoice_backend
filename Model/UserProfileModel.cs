using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Invoice_Application.Model
{
    public class UserProfileModel
    {
        public string ClinicName { get; set; } = null!;
        public string LicenseNumber { get; set; } = null!;
        public string DoctorName { get; set; } = null!;
        public string? Specialization { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string UserName { get; set; } = null!;
        public string? Password { get; set; }
    }
}

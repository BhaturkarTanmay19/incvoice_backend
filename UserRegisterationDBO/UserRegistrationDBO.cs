using Invoice_Application.Model;
using Invoice_Application.Models;

namespace Invoice_Application.UserRegisterationDBO
{
    public class UserRegistrationDBO
    {
        public bool UserRegistrationinDB(UserProfileModel userProfile)
        {
            try
            {
                AppDbContext dbContext = new AppDbContext();
                UserProfile user = new UserProfile
                {
                    ClinicName = userProfile.ClinicName,
                    LicenseNumber = userProfile.LicenseNumber,
                    DoctorName = userProfile.DoctorName,
                    Specialization = userProfile.Specialization,
                    ContactNumber = userProfile.ContactNumber,
                    Email = userProfile.Email,
                    AddressLine = userProfile.Address,
                    City = userProfile.City,
                    BankName = userProfile.BankName,
                    AccountNumber = userProfile.AccountNumber,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    Username = userProfile.UserName,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(userProfile.Password)
                };
                dbContext.UserProfiles.Add(user);
                dbContext.SaveChanges();
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error during user registration: {ex.Message}");
                return false;
            }
        }
    }
}

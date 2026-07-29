using Invoice_Application.UserRegisterationDBO;
using Invoice_Application.Model;
namespace Invoice_Application.Service
{
    public class UserRegisterService
    {
        public bool UserRegistrationinDB(UserProfileModel userProfile)
        {
            UserRegistrationDBO userDBO = new UserRegistrationDBO();
            try
            {
                //UserRegistrationDBO.UserRegistrationDBO userDBO = new UserRegistrationDBO.UserRegistrationDBO();
                return userDBO.UserRegistrationinDB(userProfile);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error in UserRegisterService: {ex.Message}");
                return false;
            }
        }
    }
}

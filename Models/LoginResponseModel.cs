namespace Invoice_Application.Models
{
    public class LoginResponseModel
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? AccessToken { get; set; }
        public int ExpiresIn { get; set; }

    }
}

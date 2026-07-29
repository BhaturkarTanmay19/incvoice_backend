using Invoice_Application.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.WebSockets;
using System.Security.Claims;
using System.Text;

namespace Invoice_Application.Service
{
    public class JwtService
    {
        private readonly AppDbContext _dbContext;
        private readonly IConfiguration _configuration;

        public JwtService(AppDbContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _configuration = configuration;
        }
        public LoginResponseModel? Authenticate(LoginRequestModel request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return null;
            }

            var userAccount = _dbContext.UserProfiles
                .FirstOrDefault(u => u.Username == request.Username);

            if (userAccount == null || !VerifyPassword(request.Password, userAccount.PasswordHash))
            {
                return null;
            }

            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var key = _configuration["Jwt:Key"]
                      ?? throw new Exception("JWT Key not configured");

            var tokenValidityMins = _configuration.GetValue<int>("Jwt:DurationInMinutes");
            var tokenExpiry = DateTime.UtcNow.AddMinutes(tokenValidityMins);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
            new Claim(ClaimTypes.NameIdentifier, userAccount.UserId.ToString()),
            new Claim(ClaimTypes.Name, userAccount.Username)
        }),
                Expires = tokenExpiry,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    SecurityAlgorithms.HmacSha256
                )
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(securityToken);

            return new LoginResponseModel
            {
                UserId = userAccount.UserId,
                Username = userAccount.Username,
                AccessToken = accessToken,
                ExpiresIn = tokenValidityMins * 60
            };
        }

        public bool VerifyPassword(string enteredPassword, string storedPassword)
        {
            // Implement your password verification logic here
            // For example, if you are using BCrypt:
            // return BCrypt.Net.BCrypt.Verify(enteredPassword, storedHash);
            
            return BCrypt.Net.BCrypt.Verify(enteredPassword, storedPassword); // Placeholder, replace with actual verification

        }
    }
    }

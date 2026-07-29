using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Invoice_Application.Model;
using Invoice_Application.Service;

namespace Invoice_Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRegisterController : ControllerBase
    {
        [HttpPost("SaveUserInDB")]
        public IActionResult SaveUserInDB([FromBody] UserProfileModel userProfile)
        {
            UserRegisterService userRegisterService = new UserRegisterService();

            try
            {
                bool isRegistered = userRegisterService.UserRegistrationinDB(userProfile);

                if (isRegistered)
                {
                    return Ok(new
                    {
                        statuscode = StatusCodes.Status200OK,
                        message = "User registered successfully."
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        statuscode = StatusCodes.Status400BadRequest,
                        message = "Registration failed."
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "An error occurred while processing the request.",
                        error = ex.Message   // optional for debugging
                    }
                );
            }
        }

    }
}

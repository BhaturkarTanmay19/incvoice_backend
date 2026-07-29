using Invoice_Application.Models;
using Invoice_Application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invoice_Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly JwtService _jwtService;

        public AccountController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }
        [AllowAnonymous]
        [HttpPost("Login")]
        public ActionResult<LoginResponseModel> Login(LoginRequestModel request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest("Invalid request");
                }
                var result = _jwtService.Authenticate(request);
                if(result is null)
                {
                    return Unauthorized("Invalid username or password");
                }
                return Ok(result);
            }
            catch(Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "An error occurred while processing login."
                    }
                );
            }
        }

        [Authorize]
        [HttpPost("Logout")]
        public IActionResult Logout()
        {
            try
            {
                // If you issued the JWT as a cookie (e.g. "jwt"), remove it here so the browser won't send it anymore.
                if (Request.Cookies.ContainsKey("jwt"))
                {
                    Response.Cookies.Delete("jwt");
                }

                // If the client stores the token (LocalStorage / mobile secure storage), instruct client to remove it.
                // Optionally read the Authorization header for logging or future server-side revocation:
                var authHeader = Request.Headers["Authorization"].ToString();
                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                {
                    var token = authHeader.Substring("Bearer ".Length).Trim();
                    // NOTE: For true server-side logout you must persist the token (or its jti) in a revocation table
                    // and check that table in your authentication middleware on each request.
                    // _jwtService.RevokeToken(token); // implement this if you add a revocation store.
                }

                return Ok(new
                {
                    statuscode = StatusCodes.Status200OK,
                    message = "Logged out successfully. Please remove the token on the client. Implement server-side revocation if you need immediate invalidation."
                });
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "An error occurred while processing logout."
                    }
                );
            }
        }
        /* public IActionResult Index()
         {
             return View();
         }*/
    }
}

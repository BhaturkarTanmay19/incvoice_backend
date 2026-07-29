using Microsoft.AspNetCore.Mvc;

namespace Invoice_Application.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult CheckUserLogin()
        {
            return View();
        }
    }
}

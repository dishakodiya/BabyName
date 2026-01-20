using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;

namespace themebabyname.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoginController : Controller
    {
        private readonly AuthService _authService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoginController(AuthService authService, IHttpContextAccessor httpContextAccessor)
        {
            _authService = authService;
            _httpContextAccessor = httpContextAccessor;
        }

        #region Login - GET
        [HttpGet]
        public IActionResult Login() => View();
        #endregion

        #region Login - POST
        [HttpPost]
        public async Task<IActionResult> Login(string Username, string Password, string Role)
        {
            var jsonData = await _authService.AuthenticateUserAsync(Username, Password, Role);

            if (jsonData == null)
            {
                ViewBag.Error = "Invalid Username or Password";
                return View();
            }

            // Deserialize response from AuthService
            var data = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(jsonData);
            string token = data.ContainsKey("token") ? data["token"] : null;
            int userId = data.ContainsKey("userId") ? (int)data["userId"] : 0;

            if (string.IsNullOrEmpty(token) || userId == 0)
            {
                ViewBag.Error = "Invalid login credentials.";
                return View();
            }

            //  Save JWT and User Info in Session
            _httpContextAccessor.HttpContext.Session.SetString("JWTToken", token);
            _httpContextAccessor.HttpContext.Session.SetInt32("UserId", userId);
            _httpContextAccessor.HttpContext.Session.SetString("UserRole", Role);

            //  Add claims for Cookie Authentication
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, Username),
                new Claim(ClaimTypes.Role, Role),
                new Claim("UserId", userId.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true, // keep logged in
                    ExpiresUtc = DateTime.UtcNow.AddHours(2) // session timeout
                });

            //  Redirect based on role
            if (Role == "admin")
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            else
                return RedirectToAction("Index", "Home", new { area = "" });
        }
        #endregion
        #region Logout
        public async Task<IActionResult> Logout()
        {
            _httpContextAccessor.HttpContext.Session.Clear();

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Login", new { area = "" });
        }
        #endregion
    }
}

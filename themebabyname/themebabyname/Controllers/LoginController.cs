using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using themebabyname.Areas.Admin.Controllers;
using themebabyname.Areas.Admin.Models;

namespace themebabyname.Controllers
{
    public class LoginController : Controller
    {
        private readonly AuthService _authService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly HttpClient _client;

        public LoginController(AuthService authService, IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _authService = authService;
            _httpContextAccessor = httpContextAccessor;
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7205/api/");
        }

        // --------------------- LOGIN ---------------------
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string Username, string Password, string Role)
        {
            var jsonData = await _authService.AuthenticateUserAsync(Username, Password, Role);

            if (jsonData == null)
            {
                ViewBag.Error = "Invalid Username or Password";
                return View();
            }

            var data = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(jsonData);
            string token = data["token"];
            int userId = 0;

            if (data.ContainsKey("user"))
            {
                var userObject = data["user"];
                userId = userObject.userId;
            }

            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Error = "Invalid Username or Password";
                return View();
            }

            // Store session
            _httpContextAccessor.HttpContext.Session.SetString("JWTToken", token);
            _httpContextAccessor.HttpContext.Session.SetString("UserRole", Role);
            _httpContextAccessor.HttpContext.Session.SetInt32("UserId", userId);

            // Cookie Authentication
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, Username),
                new Claim(ClaimTypes.Role, Role),
                new Claim("UserId", userId.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            // Redirect by role
            if (Role == "admin")
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            else
                return RedirectToAction("Index", "Home", new { area = "" });
        }

        // --------------------- LOGOUT ---------------------
        public async Task<IActionResult> Logout()
        {
            _httpContextAccessor.HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Login");
        }

        // --------------------- REGISTER / ADD USER ---------------------
        [HttpGet]
        public IActionResult UserAddEdit()
        {
            ViewData["Title"] = "Register";
            return View(new User());
        }

        [HttpPost]
        public async Task<IActionResult> UserAddEdit(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            // Default values
            user.UserId = 0;
            user.Created = DateOnly.FromDateTime(DateTime.Now);
            user.Role = "user";

            var content = new StringContent(JsonConvert.SerializeObject(user),
                                            Encoding.UTF8,
                                            "application/json");

            // Add JWT Token if exists
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWTToken");
            if (!string.IsNullOrEmpty(token))
            {
                _client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            var response = await _client.PostAsync("User", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "API error: " + response.StatusCode;
                return View(user);
            }

            return RedirectToAction("Login");
        }
    }
}



//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;
//using System.Net.Http;
//using System.Security.Claims;
//using System.Text;
//using themebabyname.Areas.Admin.Controllers;
//using themebabyname.Areas.Admin.Models;

//namespace themebabyname.Controllers
//{
//    public class LoginController : Controller
//    {

//        private readonly AuthService _authService;
//        private readonly IHttpContextAccessor _httpContextAccessor;
//        private readonly HttpClient _client;


//        public LoginController(AuthService authService ,IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
//        {
//            _client = httpClientFactory.CreateClient();
//            _authService = authService;
//            _httpContextAccessor = httpContextAccessor;
//            _client.BaseAddress = new Uri("https://localhost:7205/api/");

//        }

//        [HttpGet]
//        public IActionResult Login() => View();

//        [HttpPost]
//        public async Task<IActionResult> Login(string Username, string Password, string Role)
//        {
//            var jsonData = await _authService.AuthenticateUserAsync(Username, Password, Role);

//            if (jsonData == null)
//            {
//                ViewBag.Error = "Invalid Username Password";
//                return View();
//            }

//            var data = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(jsonData);
//            string token = data["token"];
//            //int userID = User.
//            int userId = 0;
//            if (data.ContainsKey("user"))
//            {
//                var userObject = data["user"];
//                userId = userObject.userId;
//            }


//            if (string.IsNullOrEmpty(token))
//            {
//                ViewBag.Error = "Invalid Username Password.";
//                return View();
//            }

//            _httpContextAccessor.HttpContext.Session.SetString("JWTToken", token);
//            _httpContextAccessor.HttpContext.Session.SetString("UserRole", Role);
//            _httpContextAccessor.HttpContext.Session.SetInt32("UserId", userId);


//            // ✅ Cookie Authentication
//            var claims = new List<Claim>
//            {
//                new Claim(ClaimTypes.Name, Username),
//                new Claim(ClaimTypes.Role, Role),
//                new Claim("UserId", userId.ToString()) 
//            };

//            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
//            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

//            if (Role == "admin")
//            {
//                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

//            }
//            else
//            {
//                return RedirectToAction("Index", "Home", new { area = "" });

//            }
//        }
//        public async Task<IActionResult> LogoutAsync()
//        {
//            _httpContextAccessor.HttpContext.Session.Clear();
//            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
//            return RedirectToAction("Login", "Login", new { area = "" });

//        }




//        public async Task<IActionResult> UserAddEdit()
//        {
//            return View(new User());
//        }

//        [HttpPost]
//        public async Task<IActionResult> UserAddEdit(User user)
//        {
//            if (!ModelState.IsValid)
//            {
//                return View(user);
//            }

//            // Set default values
//            user.UserId = 0;
//            user.Created = DateOnly.FromDateTime(DateTime.Now);
//            user.Role = "user";   // Default Role = user

//            var content = new StringContent(JsonConvert.SerializeObject(user),
//                                            Encoding.UTF8,
//                                            "application/json");

//            var response = await _client.PostAsync("User", content);

//            return RedirectToAction("Login");  // After register -> login
//        }


//    }
//}

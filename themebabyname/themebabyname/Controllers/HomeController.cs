using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Diagnostics;
using themebabyname.Areas.Admin.Models;
using themebabyname.Models;

namespace themebabyname.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public HomeController(ILogger<HomeController> logger, IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7205/api/");
            _httpContextAccessor = httpContextAccessor;
        }
        private void AddJwtToken()
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWTToken");
            if (!string.IsNullOrEmpty(token))
            {
                _client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }
        private async Task LoadCategoryDropdown()
        {
            var categoryResponse = await _client.GetAsync("BabyName/dropdown/Category"); 
            var category = JsonConvert.DeserializeObject<List<CategoryDropDownModel>>(await categoryResponse.Content.ReadAsStringAsync());
            ViewBag.CategoryList = new SelectList(category, "CategoryId", "CategoryName");
        }
        private async Task LoadReligionDropdown()
        {
            var religionResponse = await _client.GetAsync("BabyName/dropdown/Religion");
            var religions = JsonConvert.DeserializeObject<List<ReligionDropDownModel>>(await religionResponse.Content.ReadAsStringAsync());
            ViewBag.ReligionList = new SelectList(religions, "ReligionId", "ReligionName");
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchName, string? gender, int? categoryId, int? religionId)
        {
            AddJwtToken(); 

            int? userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");
            ViewBag.UserId = userId ?? 0;

            await LoadCategoryDropdown();
            await LoadReligionDropdown();

            List<BabyName> babyNames = new List<BabyName>();

            try
            {
                var url = "BabyName/filterbyCategoryAndReligionAndGenderCharacter?";

                if (!string.IsNullOrWhiteSpace(searchName))
                    url += $"&letter={searchName}";

                if (!string.IsNullOrWhiteSpace(gender) && gender != "All Genders")
                    url += $"&GenderName={gender}";

                if (categoryId.HasValue)
                    url += $"&CategoryId={categoryId}";

                if (religionId.HasValue)
                    url += $"&ReligionId={religionId}";

                var response = await _client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    babyNames = JsonConvert.DeserializeObject<List<BabyName>>(jsonString) ?? new List<BabyName>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching baby names from API.");
            }

            return View(babyNames);
        }

        public async Task<IActionResult> Favorites()
        {
            int? userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");

            if (userId == null || userId == 0)
            {
                return RedirectToAction("Login", "Login"); 
            }

            ViewBag.UserId = userId;

            try
            {
                AddJwtToken();
                var response = await _client.GetAsync($"FavoriteBabyName/{userId}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to load favorites for UserId {UserId}. Status: {StatusCode}", userId, response.StatusCode);
                    ViewBag.ErrorMessage = "Could not load your favorites. Please try again later.";
                    return View(new List<BabyName>());
                }

                var json = await response.Content.ReadAsStringAsync();

                // If API returns array directly
                var favorites = JsonConvert.DeserializeObject<List<BabyName>>(json) ?? new List<BabyName>();

                return View(favorites);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching favorites for UserId {UserId}", userId);
                ViewBag.ErrorMessage = "Something went wrong while loading favorites.";
                return View(new List<BabyName>());
            }
        }



        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}
    }
}


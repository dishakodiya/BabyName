using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace themebabyname.Controllers
{
    public class HoroscopeController : Controller
    {
        private readonly HttpClient _httpClient;

        public HoroscopeController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7205"); // 👈 Your API base URL
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string sign, string day = "today")
        {
            var response = await _httpClient.GetAsync($"/api/Horoscope/horoscope?sign={sign}&day={day}");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Failed to fetch horoscope.";
                return View();
            }

            var json = await response.Content.ReadAsStringAsync();

            // Deserialize dynamic JSON (no DB needed)
            var data = JsonSerializer.Deserialize<Dictionary<string, object>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(data);
        }

        //[HttpGet]
        //public IActionResult LoadPartial()
        //{
        //    return PartialView("~/Views/Shared/_Horoscope.cshtml");
        //}

        //[HttpPost]
        //public async Task<IActionResult> Index(string sign, string day)
        //{
        //    var response = await _httpClient.GetAsync($"/api/Horoscope/horoscope?sign={Uri.EscapeDataString(sign)}&day={Uri.EscapeDataString(day)}");
        //    if (!response.IsSuccessStatusCode)
        //    {
        //        ViewBag.Error = "Failed to fetch horoscope.";
        //        return PartialView("~/Views/Shared/_Horoscope.cshtml");
        //    }

        //    var json = await response.Content.ReadAsStringAsync();
        //    var data = JsonSerializer.Deserialize<Dictionary<string, object>>(json, new JsonSerializerOptions
        //    {
        //        PropertyNameCaseInsensitive = true
        //    });

        //    return PartialView("~/Views/Shared/_Horoscope.cshtml", data);
        //}

    }
}

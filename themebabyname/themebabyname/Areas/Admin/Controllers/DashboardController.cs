using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using themebabyname.Areas.Admin.Models;

namespace themebabyname.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public DashboardController(IHttpClientFactory httpClientFactory,IHttpContextAccessor httpContextAccessor)
        {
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


        public async Task<IActionResult> Index()
        {
            AddJwtToken();

            var viewModel = new Dashboard();

            var response = await _client.GetAsync("BabyName/count");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                viewModel.BabyNameCount = JsonConvert.DeserializeObject<int>(json);
            }
            else
            {
                viewModel.BabyNameCount = 0; 
            }

            // Get category Count
            var CategoryResponse = await _client.GetAsync("Categorie/count");
            if (CategoryResponse.IsSuccessStatusCode)
            {
                var json = await CategoryResponse.Content.ReadAsStringAsync();
                viewModel.CategoryCount = JsonConvert.DeserializeObject<int>(json);
            }
            else
            {
                viewModel.CategoryCount = 0;

            }
            // get religion count
            var ReligionResponse = await _client.GetAsync("Religion/count");
            if (ReligionResponse.IsSuccessStatusCode)
            {
                var json = await ReligionResponse.Content.ReadAsStringAsync();
                viewModel.ReligionCount = JsonConvert.DeserializeObject<int>(json);
            }
            else
            {
                viewModel.ReligionCount = 0;

            }

            // Get User Count
            var userResponse = await _client.GetAsync("User/count");
            if (userResponse.IsSuccessStatusCode)
            {
                var json = await userResponse.Content.ReadAsStringAsync();
                viewModel.UserCount = JsonConvert.DeserializeObject<int>(json);
            }
            else
            {
                viewModel.UserCount = 0;

            }

            var babyResponse = await _client.GetAsync("BabyName");
            if (babyResponse.IsSuccessStatusCode)
            {
                var json = await babyResponse.Content.ReadAsStringAsync();
                viewModel.BabyNames = JsonConvert.DeserializeObject<List<BabyName>>(json);
            }

            return View(viewModel);
        }





    }
}

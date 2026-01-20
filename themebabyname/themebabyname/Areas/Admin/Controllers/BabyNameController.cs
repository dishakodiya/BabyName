using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using themebabyname.Areas.Admin.Models;

namespace themebabyname.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class BabyNameController : Controller
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public BabyNameController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7205/api/");
            _httpContextAccessor = httpContextAccessor;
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
        public async Task<IActionResult> BabyNameList()
        {
            AddJwtToken(); //  Add token before calling API

            var response = await _client.GetAsync("BabyName");
            if (!response.IsSuccessStatusCode)
                return View(new List<BabyName>());

            var json = await response.Content.ReadAsStringAsync();
            var names = JsonConvert.DeserializeObject<List<BabyName>>(json);
            return View(names);
        }

        public async Task<IActionResult> BabyNameDelete(int id)
        {
            AddJwtToken(); //  Add token before calling API

            var response = await _client.DeleteAsync($"BabyName/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                //TempData["ErrorMessage"] = $"Delete failed: {errorMessage}";
                TempData["ErrorMessage"] = "Cannot delete Religion. It is used in another table";

                return RedirectToAction("BabyNameList");
            }

            TempData["SuccessMessage"] = "Name deleted successfully.";
            return RedirectToAction("BabyNameList");
        }

        //private async Task LoadUsersDropdown()
        //{
        //    AddJwtToken(); // Add token before calling API

        //    var userResponse = await _client.GetAsync("Categorie/dropdown/user"); // Update with actual User API path
        //    var users = JsonConvert.DeserializeObject<List<UserDropDownModel>>(await userResponse.Content.ReadAsStringAsync());
        //    ViewBag.UserList = new SelectList(users, "UserId", "UserName");
        //}

        
        private async Task LoadCategoryDropdown()
        {
            AddJwtToken(); // Add token before calling API

            var categoryResponse = await _client.GetAsync("BabyName/dropdown/Category"); // Update with actual User API path
            var category = JsonConvert.DeserializeObject<List<CategoryDropDownModel>>(await categoryResponse.Content.ReadAsStringAsync());
            ViewBag.CategoryList = new SelectList(category, "CategoryId", "CategoryName");
        }


        private async Task LoadReligionDropdown()
        {
            AddJwtToken(); //  Add token before calling API

            var religionResponse = await _client.GetAsync("BabyName/dropdown/Religion"); // Update with actual User API path
            var religion = JsonConvert.DeserializeObject<List<ReligionDropDownModel>>(await religionResponse.Content.ReadAsStringAsync());
            ViewBag.ReligionList = new SelectList(religion, "ReligionId", "ReligionName");
        }

        
        public async Task<IActionResult> BabyNameAddEdit(int? id)
        {
            AddJwtToken();

            await LoadCategoryDropdown();
            await LoadReligionDropdown();

            BabyName model = new BabyName();
            if (id.HasValue)
            {
                var response = await _client.GetAsync($"BabyName/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                model = JsonConvert.DeserializeObject<BabyName>(await response.Content.ReadAsStringAsync());
            }
            else
            {
                // Set logged-in user ID in Add mode
                int? userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");
                if (userId.HasValue)
                    model.UserId = userId.Value;
            }

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> BabyNameAddEdit(BabyName babyName)
        {
            AddJwtToken();

            await LoadCategoryDropdown();
            await LoadReligionDropdown();

            if (!ModelState.IsValid)
                return View(babyName);

            // Get logged-in UserId from session
            int? userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");
            if (userId.HasValue)
            {
                babyName.UserId = userId.Value;
            }

            // Set CategoryName from CategoryId
            if (babyName.CategoryId.HasValue)
            {
                var categoryResponse = await _client.GetAsync($"BabyName/dropdown/Category");
                if (categoryResponse.IsSuccessStatusCode)
                {
                    var categoryList = JsonConvert.DeserializeObject<List<CategoryDropDownModel>>(await categoryResponse.Content.ReadAsStringAsync());
                    var cat = categoryList.FirstOrDefault(c => c.CategoryId == babyName.CategoryId.Value);
                    if (cat != null)
                        babyName.CategoryName = cat.CategoryName;
                }
            }

            // Set ReligionName from ReligionId
            if (babyName.ReligionId.HasValue)
            {
                var religionResponse = await _client.GetAsync($"BabyName/dropdown/Religion");
                if (religionResponse.IsSuccessStatusCode)
                {
                    var religionList = JsonConvert.DeserializeObject<List<ReligionDropDownModel>>(await religionResponse.Content.ReadAsStringAsync());
                    var rel = religionList.FirstOrDefault(r => r.ReligionId == babyName.ReligionId.Value);
                    if (rel != null)
                        babyName.Religion = rel.ReligionName;
                }
            }

            babyName.Modified = DateOnly.FromDateTime(DateTime.Now);
            if (babyName.NameId == 0)
            {
                babyName.Created = DateOnly.FromDateTime(DateTime.Now);
            }

            var content = new StringContent(
                JsonConvert.SerializeObject(babyName),
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response;
            if (babyName.NameId == 0)
                response = await _client.PostAsync("BabyName", content);
            else
                response = await _client.PutAsync($"BabyName/{babyName.NameId}", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", "Save failed: " + error);
                return View(babyName);
            }

            return RedirectToAction("BabyNameList");
        }


    }
}

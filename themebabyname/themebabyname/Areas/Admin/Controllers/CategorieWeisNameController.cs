using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Reflection;
using System.Text;
using themebabyname.Areas.Admin.Models;
using themebabyname.Models;

namespace themebabyname.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class CategorieWeisNameController : Controller
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public CategorieWeisNameController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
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

        public async Task<IActionResult> CategorieWeisNameList()
        {
            AddJwtToken(); // Add token before calling API

            var response = await _client.GetAsync("CategorieWeisName");
            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<themebabyname.Areas.Admin.Models.CategorieWeisName>>(json);

            // Fetch all baby names for mapping NameId to Name
            var babynameResponse = await _client.GetAsync("CategorieWeisName/dropdown/BabyName");
            var babynameList = JsonConvert.DeserializeObject<List<BabyNameDropDownModel>>(await babynameResponse.Content.ReadAsStringAsync());

            // Fetch all categories for mapping CategoryId to CategoryName
            var categoryResponse = await _client.GetAsync("BabyName/dropdown/Category");
            var categoryList = JsonConvert.DeserializeObject<List<CategoryDropDownModel>>(await categoryResponse.Content.ReadAsStringAsync());

            // Map Name and CategoryName property for each item
            foreach (var item in list)
            {
                if (item.NameId.HasValue)
                {
                    var baby = babynameList.FirstOrDefault(b => b.NameId == item.NameId.Value);
                    if (baby != null)
                        item.Name = baby.Name;
                }
                if (item.CategoryId.HasValue)
                {
                    var cat = categoryList.FirstOrDefault(c => c.CategoryId == item.CategoryId.Value);
                    if (cat != null)
                        item.CategoryName = cat.CategoryName;
                }
            }

            return View(list);
        }


        public async Task<IActionResult> CategorieWeisNameDelete(int id)
        {
            AddJwtToken(); //  Add token before calling API

            var response = await _client.DeleteAsync($"CategorieWeisName/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                //TempData["ErrorMessage"] = $"Delete failed: {errorMessage}";
                TempData["ErrorMessage"] = "Cannot delete category. It is used in another table";

                return RedirectToAction("CategorieWeisNameList");
            }

            TempData["SuccessMessage"] = "Category deleted successfully.";
            return RedirectToAction("CategorieWeisNameList");
        }

        private async Task LoadDropdowns()
        {
            AddJwtToken(); //  Add token before calling API

            var userResponse = await _client.GetAsync("Categorie/dropdown/user");
            var users = JsonConvert.DeserializeObject<List<themebabyname.Areas.Admin.Models.UserDropDownModel>>(await userResponse.Content.ReadAsStringAsync());
            ViewBag.UserList = new SelectList(users, "UserId", "UserName");

            var categoryResponse = await _client.GetAsync("BabyName/dropdown/Category");
            var categories = JsonConvert.DeserializeObject<List<CategoryDropDownModel>>(await categoryResponse.Content.ReadAsStringAsync());
            ViewBag.CategoryList = new SelectList(categories, "CategoryId", "CategoryName");

            var babynameResponse = await _client.GetAsync("CategorieWeisName/dropdown/BabyName");
            var babyname = JsonConvert.DeserializeObject<List<BabyNameDropDownModel>>(await babynameResponse.Content.ReadAsStringAsync());
            ViewBag.BabyNameList = new SelectList(babyname, "NameId", "Name");
        }

        public async Task<IActionResult> CategorieWeisNameAddEdit(int? id)
        {
            AddJwtToken(); //  Add token before calling API

            await LoadDropdowns();

            CategorieWeisName model = new CategorieWeisName();
            if (id.HasValue)
            {
                var response = await _client.GetAsync($"CategorieWeisName/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                model = JsonConvert.DeserializeObject<CategorieWeisName>(await response.Content.ReadAsStringAsync());
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CategorieWeisNameAddEdit(CategorieWeisName model)
        {
            AddJwtToken(); //  Add token before calling API
            await LoadDropdowns();

            if (!ModelState.IsValid)
                return View(model);

            // Always set Name from NameId
            if (model.NameId.HasValue)
            {
                var babynameResponse = await _client.GetAsync($"BabyName/{model.NameId.Value}");
                if (babynameResponse.IsSuccessStatusCode)
                {
                    var babyJson = await babynameResponse.Content.ReadAsStringAsync();
                    var baby = JsonConvert.DeserializeObject<BabyNameDropDownModel>(babyJson);
                    if (baby != null)
                        model.Name = baby.Name;
                }
            }

            if (model.CategorieWeisNamesId == 0)
            {
                model.Created = DateOnly.FromDateTime(DateTime.Now);
                var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
                var response = await _client.PostAsync("CategorieWeisName", content);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", "Add failed: " + error);
                    return View(model);
                }
            }
            else
            {
                model.Modified = DateOnly.FromDateTime(DateTime.Now);
                var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
                var response = await _client.PutAsync($"CategorieWeisName/{model.CategorieWeisNamesId}", content);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", "Update failed: " + error);
                    return View(model);
                }
            }

            return RedirectToAction("CategorieWeisNameList");
        }

    }
}



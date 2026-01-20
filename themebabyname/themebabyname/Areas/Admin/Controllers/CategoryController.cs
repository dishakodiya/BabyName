using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Reflection;
using System.Text;
using themebabyname.Areas.Admin.Models;

namespace themebabyname.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CategoryController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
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

        public async Task<IActionResult> CategorieList()
        {
            AddJwtToken();
            var response = await _client.GetAsync("Categorie");
            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<themebabyname.Areas.Admin.Models.Category>>(json);
            return View(list);
        }

        public async Task<IActionResult> Delete(int id)
        {
            AddJwtToken(); // Add token before calling API
            var response = await _client.DeleteAsync($"Categorie/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                //TempData["ErrorMessage"] = $"Delete failed: {errorMessage}";
                TempData["ErrorMessage"] = "Cannot delete category. It is used in another table";

                return RedirectToAction("CategorieList");
            }

            TempData["SuccessMessage"] = "Category deleted successfully.";
            return RedirectToAction("CategorieList");
        }


        private async Task LoadUsersDropdown()
        {
            AddJwtToken(); //  Add token before calling API

            var response = await _client.GetAsync("Categorie/dropdown/user"); // API should return List<UserDropDownModel>
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var users = JsonConvert.DeserializeObject<List<UserDropDownModel>>(json);
                ViewBag.UserList = new SelectList(users, "UserId", "UserName");
            }
            //else
            //{
            //    ViewBag.UserList = new SelectList(Enumerable.Empty<SelectListItem>());
            //}
        }

        public async Task<IActionResult> CategoryAddEdit(int? id)
        {
            AddJwtToken(); // Add token before calling API

            await LoadUsersDropdown();

            Category model = new Category();

            if (id.HasValue)
            {
                var response = await _client.GetAsync($"Categorie/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var json = await response.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<Category>(json);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CategoryAddEdit(Category category)
        {
            AddJwtToken(); // Add token before calling API
            await LoadUsersDropdown();

            if (!ModelState.IsValid)
                return View(category);

            if (category.CategoryId == 0 || category.CategoryId == null)
            {
                category.Created = DateOnly.FromDateTime(DateTime.Now);

                var content = new StringContent(JsonConvert.SerializeObject(category), Encoding.UTF8, "application/json");
                var response = await _client.PostAsync("Categorie", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", "Add failed: " + error);
                    return View(category);
                }
            }
            else
            {
                category.Modified = DateOnly.FromDateTime(DateTime.Now);


                var content = new StringContent(JsonConvert.SerializeObject(category), Encoding.UTF8, "application/json");
                var response = await _client.PutAsync($"Categorie/{category.CategoryId}", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", "Update failed: " + error);
                    return View(category);
                }
            }

            return RedirectToAction("CategorieList");
        }
    }

}


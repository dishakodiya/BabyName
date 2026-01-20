using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using themebabyname.Areas.Admin.Models;

namespace themebabyname.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class ReligionController : Controller
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public ReligionController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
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
        public async Task<IActionResult> ReligionList()
        {
            AddJwtToken(); //  Add token before calling API
            var response = await _client.GetAsync("Religion");
            var res = response.Content.ReadAsStringAsync();
            TempData["res"] = res;
            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<themebabyname.Areas.Admin.Models.Religion>>(json);
            return View(list);
        }

        public async Task<IActionResult> Delete(int id)
        {
            AddJwtToken(); //  Add token before calling API
            var response = await _client.DeleteAsync($"Religion/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                //TempData["ErrorMessage"] = $"Delete failed: {errorMessage}";
                TempData["ErrorMessage"] = "Cannot delete Religion. It is used in another table";

                return RedirectToAction("ReligionList");
            }

            TempData["SuccessMessage"] = "Religion deleted successfully.";
            return RedirectToAction("ReligionList");
        }

        private async Task LoadUsersDropdown()
        {
            AddJwtToken(); //  Add token before calling API
            var userResponse = await _client.GetAsync("Categorie/dropdown/user"); // Update with actual User API path
            var users = JsonConvert.DeserializeObject<List<UserDropDownModel>>(await userResponse.Content.ReadAsStringAsync());
            ViewBag.UserList = new SelectList(users, "UserId", "UserName");
        }

        public async Task<IActionResult> ReligionAddEdit(int? id)
        {
            AddJwtToken(); //  Add token before calling API
            await LoadUsersDropdown();

            Religion model = new Religion();
            if (id.HasValue)
            {
                var response = await _client.GetAsync($"Religion/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                model = JsonConvert.DeserializeObject<Religion>(await response.Content.ReadAsStringAsync());
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ReligionAddEdit(Religion religion)
        {
            AddJwtToken(); //  Add token before calling API
            await LoadUsersDropdown();

            if (!ModelState.IsValid)
                return View(religion);

            if (religion.ReligionId == 0)
            {
                religion.Created = DateOnly.FromDateTime(DateTime.Now);

                var content = new StringContent(JsonConvert.SerializeObject(religion), Encoding.UTF8, "application/json");
                var response = await _client.PostAsync("Religion", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", "Add failed: " + error);
                    return View(religion);
                }
            }
            else
            {
                religion.Modified = DateOnly.FromDateTime(DateTime.Now);


                var content = new StringContent(JsonConvert.SerializeObject(religion), Encoding.UTF8, "application/json");
                var response = await _client.PutAsync($"Religion/{religion.ReligionId}", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", "Update failed: " + error);
                    return View(religion);
                }
            }

            return RedirectToAction("ReligionList");
        }
    }
}

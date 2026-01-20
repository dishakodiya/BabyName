using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using themebabyname.Areas.Admin.Models;
using themebabyname.Models;

namespace themebabyname.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ReligionsWeisNameController : Controller
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public ReligionsWeisNameController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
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
        public async Task<IActionResult> ReligionsWeisNameList()
        {
            AddJwtToken(); //  Add token before calling API
            var response = await _client.GetAsync("ReligionsWeisName");
            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<ReligionsWeisName>>(json);

            var babynameResponse = await _client.GetAsync("CategorieWeisName/dropdown/BabyName");
            var babynameList = JsonConvert.DeserializeObject<List<BabyNameDropDownModel>>(await babynameResponse.Content.ReadAsStringAsync());

            var religionResponse = await _client.GetAsync("BabyName/dropdown/Religion");
            var religionList = JsonConvert.DeserializeObject<List<ReligionDropDownModel>>(await religionResponse.Content.ReadAsStringAsync());

            foreach (var item in list)
            {
                if (item.NameId.HasValue)
                {
                    var baby = babynameList.FirstOrDefault(b => b.NameId == item.NameId.Value);
                    if (baby != null)
                        item.Name = baby.Name;
                }

                if (item.ReligionId.HasValue)
                {
                    var rel = religionList.FirstOrDefault(r => r.ReligionId == item.ReligionId.Value);
                    if (rel != null)
                        item.Religion = rel.ReligionName;
                }
            }

            return View(list);
        }

        public async Task<IActionResult> ReligionsWeisNameDelete(int id)
        {
            AddJwtToken(); //  Add token before calling API

            var response = await _client.DeleteAsync($"ReligionsWeisName/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Cannot delete. It might be used in another table.";
                return RedirectToAction("ReligionsWeisNameList");
            }

            TempData["SuccessMessage"] = "Deleted successfully.";
            return RedirectToAction("ReligionsWeisNameList");
        }

        private async Task LoadDropdowns()
        {
            AddJwtToken(); //  Add token before calling API
            var userResponse = await _client.GetAsync("Categorie/dropdown/user");
            var users = JsonConvert.DeserializeObject<List<themebabyname.Areas.Admin.Models.UserDropDownModel>>(await userResponse.Content.ReadAsStringAsync());
            ViewBag.UserList = new SelectList(users, "UserId", "UserName");

            var religionResponse = await _client.GetAsync("BabyName/dropdown/Religion");
            var religions = JsonConvert.DeserializeObject<List<ReligionDropDownModel>>(await religionResponse.Content.ReadAsStringAsync());
            ViewBag.ReligionList = new SelectList(religions, "ReligionId", "ReligionName");

            var babynameResponse = await _client.GetAsync("CategorieWeisName/dropdown/BabyName");
            var babyname = JsonConvert.DeserializeObject<List<BabyNameDropDownModel>>(await babynameResponse.Content.ReadAsStringAsync());
            ViewBag.BabyNameList = new SelectList(babyname, "NameId", "Name");
        }

        public async Task<IActionResult> ReligionsWeisNameAddEdit(int? id)
        {
            AddJwtToken(); //  Add token before calling API
            await LoadDropdowns();
            ReligionsWeisName model = new ReligionsWeisName();

            if (id.HasValue)
            {
                var response = await _client.GetAsync($"ReligionsWeisName/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                model = JsonConvert.DeserializeObject<ReligionsWeisName>(await response.Content.ReadAsStringAsync());
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ReligionsWeisNameAddEdit(ReligionsWeisName model)
        {
            AddJwtToken(); //  Add token before calling API
            await LoadDropdowns();

            if (!ModelState.IsValid)
                return View(model);

            // Get Name from NameId
            if (model.NameId.HasValue)
            {
                var babyResponse = await _client.GetAsync($"BabyName/{model.NameId.Value}");
                if (babyResponse.IsSuccessStatusCode)
                {
                    var babyJson = await babyResponse.Content.ReadAsStringAsync();
                    var baby = JsonConvert.DeserializeObject<BabyNameDropDownModel>(babyJson);
                    if (baby != null)
                        model.Name = baby.Name;
                }
            }

            // Get Religion from ReligionId
            if (model.ReligionId.HasValue)
            {
                var religionResponse = await _client.GetAsync($"Religions/{model.ReligionId.Value}");
                if (religionResponse.IsSuccessStatusCode)
                {
                    var religionJson = await religionResponse.Content.ReadAsStringAsync();
                    var religion = JsonConvert.DeserializeObject<ReligionDropDownModel>(religionJson);
                    if (religion != null)
                        model.Religion = religion.ReligionName;
                }
            }

            if (model.ReligionsWeisNamesId == 0)
            {
                model.Created = DateOnly.FromDateTime(DateTime.Now);
                var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
                var response = await _client.PostAsync("ReligionsWeisName", content);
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
                var response = await _client.PutAsync($"ReligionsWeisName/{model.ReligionsWeisNamesId}", content);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", "Update failed: " + error);
                    return View(model);
                }
            }

            return RedirectToAction("ReligionsWeisNameList");
        }
    }
}

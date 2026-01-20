using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using themebabyname.Models;

namespace themebabyname.Controllers
{
    public class ZodiacSignController : Controller
    {
        private readonly HttpClient _client;

        public ZodiacSignController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7205/api/");
        }

        public IActionResult ZodiacSignView()
        {
            return View();
        }
        public async Task<IActionResult> ZodiacSignList()
        {
            var response = await _client.GetAsync("ZodiacSign");
            if (!response.IsSuccessStatusCode)
                return View(new List<ZodiacSign>());

            var json = await response.Content.ReadAsStringAsync();
            var names = JsonConvert.DeserializeObject<List<ZodiacSign>>(json);
            return View(names);
        }

        public async Task<IActionResult> ZodiacSignDelete(int id)
        {
            var response = await _client.DeleteAsync($"ZodiacSign/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Cannot delete. It might be used in another table.";
                return RedirectToAction("ZodiacSignList");
            }

            TempData["SuccessMessage"] = "Deleted successfully.";
            return RedirectToAction("ZodiacSignList");
        }

        //private async Task LoadUsersDropdown()
        //{
        //    var users = new List<themebabyname.Areas.Admin.Models.UserDropDownModel>();
        //    var userResponse = await _client.GetAsync("Categorie/dropdown/user");

        //    if (userResponse.IsSuccessStatusCode)
        //    {
        //        var userJson = await userResponse.Content.ReadAsStringAsync();
        //        users = JsonConvert.DeserializeObject<List<themebabyname.Areas.Admin.Models.UserDropDownModel>>(userJson);
        //    }

        //    // Now 'users' will either contain data or be an empty list, so it will never be null.
        //    ViewBag.UserList = new SelectList(users, "UserId", "UserName");
        //}


        [HttpGet]
        public async Task<IActionResult> ZodiacSignAddEdit(int id)
        {
            //await LoadUsersDropdown();

            var model = new ZodiacSign();
            if (id > 0)
            {
                var response = await _client.GetAsync($"ZodiacSign/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    model = JsonConvert.DeserializeObject<ZodiacSign>(json);
                }
            }
            return View(model);
        }

        //[HttpPost]
        //public async Task<IActionResult> ZodiacSignAddEdit(ZodiacSign model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(model);
        //    }

        //    using var formData = new MultipartFormDataContent();
        //    formData.Add(new StringContent(model.ZodiacSignId.ToString()), "ZodiacSignId");
        //    formData.Add(new StringContent(model.Element ?? ""), "Element");
        //    formData.Add(new StringContent(model.UserId?.ToString() ?? ""), "UserId");
        //    formData.Add(new StringContent(model.Created?.ToString("o") ?? ""), "Created");

        //    // Add Image file to form data
        //    if (model.Image != null && model.Image.Length > 0)
        //    {
        //        var fileContent = new StreamContent(model.Image.OpenReadStream());
        //        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(model.Image.ContentType);
        //        formData.Add(fileContent, "Image", model.Image.FileName);
        //    }

        //    HttpResponseMessage response;
        //    if (model.ZodiacSignId == 0)
        //    {
        //        model.Created = DateOnly.FromDateTime(DateTime.Now);
        //        formData.Add(new StringContent(model.Created?.ToString("o") ?? ""), "Created");
        //        response = await _client.PostAsync("ZodiacSign", formData);
        //    }
        //    else
        //    {
        //        model.Modified = DateOnly.FromDateTime(DateTime.Now);
        //        formData.Add(new StringContent(model.Modified?.ToString("o") ?? ""), "Modified");
        //        response = await _client.PutAsync($"ZodiacSign/{model.ZodiacSignId}", formData);
        //    }

        //    if (response.IsSuccessStatusCode)
        //    {
        //        TempData["SuccessMessage"] = (model.ZodiacSignId == 0) ? "Zodiac sign added successfully." : "Zodiac sign updated successfully.";
        //        return RedirectToAction("ZodiacSignList");
        //    }
        //    else
        //    {
        //        TempData["ErrorMessage"] = (model.ZodiacSignId == 0) ? "Failed to add zodiac sign." : "Failed to update zodiac sign.";
        //        return View(model);
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> ZodiacSignAddEdit(ZodiacSign model)
        {
            //await LoadUsersDropdown();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Set Created, Modified, and UserId for new records
            if (model.ZodiacSignId == 0)
            {
                // Set the creation date
                model.Created = DateOnly.FromDateTime(DateTime.Now);
                // For new records, Modified date is typically the same as Created
                model.Modified = model.Created;
                // Set the UserId from the logged-in user's identity
                // Replace '123' with the actual way you get the current user's ID
                model.UserId = 123;
            }
            else
            {
                // Only set the Modified date for existing records
                model.Modified = DateOnly.FromDateTime(DateTime.Now);
            }

            using var formData = new MultipartFormDataContent();
            formData.Add(new StringContent(model.ZodiacSignId.ToString()), "ZodiacSignId");
            formData.Add(new StringContent(model.Element ?? ""), "Element");
            // Add UserId, Created, and Modified to formData AFTER they are set
            formData.Add(new StringContent(model.UserId?.ToString() ?? ""), "UserId");
            formData.Add(new StringContent(model.Created?.ToString("o") ?? ""), "Created");
            formData.Add(new StringContent(model.Modified?.ToString("o") ?? ""), "Modified");

            if (model.Image != null && model.Image.Length > 0)
            {
                var fileContent = new StreamContent(model.Image.OpenReadStream());
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(model.Image.ContentType);
                formData.Add(fileContent, "Image", model.Image.FileName);
            }

            HttpResponseMessage response;
            if (model.ZodiacSignId == 0)
            {
                response = await _client.PostAsync("ZodiacSign", formData);
            }
            else
            {
                response = await _client.PutAsync($"ZodiacSign/{model.ZodiacSignId}", formData);
            }

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = (model.ZodiacSignId == 0) ? "Zodiac sign added successfully." : "Zodiac sign updated successfully.";
                return RedirectToAction("ZodiacSignList");
            }
            else
            {
                TempData["ErrorMessage"] = (model.ZodiacSignId == 0) ? "Failed to add zodiac sign." : "Failed to update zodiac sign.";
                return View(model);
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Security.Cryptography.X509Certificates;
using themebabyname.Areas.Admin.Models;

namespace themebabyname.Areas.Admin.Controllers
{
    [Area("Admin")]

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


        [HttpPost]
        public async Task<IActionResult> ZodiacSignAddEdit(ZodiacSign zodiacSign)
        {
            if (!ModelState.IsValid)
            {
                var userResponse = await _client.GetAsync("Categorie/dropdown/user");
                var users = JsonConvert.DeserializeObject<List<UserDropDownModel>>(await userResponse.Content.ReadAsStringAsync());
                ViewBag.UserList = new SelectList(users, "UserId", "UserName");
            }

            using var formData = new MultipartFormDataContent();
            formData.Add(new StringContent(zodiacSign.ZodiacSignId.ToString()), "ZodiacSignId");
            formData.Add(new StringContent(zodiacSign.Element.ToString()), "Element");
            formData.Add(new StringContent(zodiacSign.UserId.ToString() ?? ""), "UserId");
            formData.Add(new StringContent(zodiacSign.Created?.ToShortDateString() ?? "-"), "Created");
            formData.Add(new StringContent(zodiacSign.Modified?.ToShortDateString() ?? "-"), "Modified");

            if (zodiacSign.Image != null && zodiacSign.Image.Length > 0)
            {
                var fileContent = new StreamContent(zodiacSign.Image.OpenReadStream());
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(zodiacSign.Image.ContentType);
                formData.Add(fileContent, "Imge", zodiacSign.Image.FileName);
            }

            if (zodiacSign.UserId == 0)
            {
                zodiacSign.Created = DateOnly.FromDateTime(DateTime.Now);
                await _client.PostAsync("zodiacSign", formData);
            }
            else
            {
                zodiacSign.Modified = DateOnly.FromDateTime(DateTime.Now);
                await _client.PutAsync($"zodiacSign/{zodiacSign.UserId}", formData);
            }

            return RedirectToAction("zodiacSignList");
        }
    }
}

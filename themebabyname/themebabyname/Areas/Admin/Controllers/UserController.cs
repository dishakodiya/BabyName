using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Drawing;
using System.Text;
using themebabyname.Areas.Admin.Models;
namespace themebabyname.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
           private readonly HttpClient _client;
           private readonly IHttpContextAccessor _httpContextAccessor;

             public UserController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
             {
                _client = httpClientFactory.CreateClient();
                _client.BaseAddress = new Uri("https://localhost:7205/api/");
                _httpContextAccessor = httpContextAccessor;
             }

             // Adds JWT token from session to request headers
             private void AddJwtToken()
             {
                  var token = _httpContextAccessor.HttpContext.Session.GetString("JWTToken");
                  if (!string.IsNullOrEmpty(token))
                  {
                        _client.DefaultRequestHeaders.Authorization =
                            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                  }
             }


        public async Task<IActionResult> UserList(int page = 1, int pageSize = 5)
        {
            AddJwtToken();
            try
            {
                var response = await _client.GetAsync($"User/GetAll?page={page}&pageSize={pageSize}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Failed to load users.";
                    return View(new PaginatedResponse<User>());
                }

                var json = await response.Content.ReadAsStringAsync();

                // ✅ Deserialize correctly
                var wrapper = JsonConvert.DeserializeObject<PaginatedResponse<User>>(json);

                return View(wrapper ?? new PaginatedResponse<User>());
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while fetching the user list.";
                return View(new PaginatedResponse<User>());
            }
        }



        public async Task<IActionResult> UserDelete(int id)
        {
                AddJwtToken();
                var response = await _client.DeleteAsync($"User/{id}");

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorMessage = await response.Content.ReadAsStringAsync();
                        TempData["ErrorMessage"] = "Cannot delete category. It is used in another table";

                        return RedirectToAction("UserList");
                    }

                    TempData["SuccessMessage"] = "Category deleted successfully.";
                    return RedirectToAction("UserList");

        }

            public async Task<IActionResult> UserAddEdit(int? id)
            {
                AddJwtToken();
                User user;
                if (id == null)
                {
                    user = new User();
                }
                else
                {
                    var response = await _client.GetAsync($"User/{id}");
                    if (!response.IsSuccessStatusCode)
                    {
                        return NotFound();
                    }
                    var json = await response.Content.ReadAsStringAsync();
                    user = JsonConvert.DeserializeObject<User>(json);
                }

                return View(user);
            }


        
            [HttpPost]
            public async Task<IActionResult> UserAddEdit(User user)
            {
            AddJwtToken();
            if (!ModelState.IsValid)
                {
                    return View(user);
                }

                var content = new StringContent(JsonConvert.SerializeObject(user), Encoding.UTF8, "application/json");

                if (user.UserId == null || user.UserId == 0)
                {
                    user.Created = DateOnly.FromDateTime(DateTime.Now);
                    var response = await _client.PostAsync("User", content);
                    //TempData["debug"] = $"[ADD] UserId={user.UserId}, Created={user.Created}, Modified={user.Modified}, Status={response.StatusCode}";
                }
                else
                {
                    user.Modified = DateOnly.FromDateTime(DateTime.Now);
                    var response = await _client.PutAsync($"User/{user.UserId}", content);
                //TempData["debug"] = $"[EDIT] UserId={user.UserId}, Created={user.Created}, Modified={user.Modified}, Status={response.StatusCode}";
            }

            return RedirectToAction("UserList");
            }



    }
}


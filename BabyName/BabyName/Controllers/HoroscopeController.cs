using BabyName.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
//using BabyName.Services;
namespace BabyName.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class HoroscopeController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public HoroscopeController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["ApiNinjas:ApiKey"];
        }
        [HttpGet("horoscope")]
        public async Task<IActionResult> GetHoroscope(string sign, string day)
        {
            try
            {
                var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"https://api.api-ninjas.com/v1/horoscope?zodiac={sign}&day={day}"
                );
                request.Headers.Add("X-Api-Key", _apiKey);

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return Content(content, "application/json");
                }
                else
                {
                    return StatusCode((int)response.StatusCode, "Failed to fetch horoscope");
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
    }
}



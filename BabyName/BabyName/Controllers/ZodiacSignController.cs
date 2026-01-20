using BabyName.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;

namespace BabyName.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZodiacSignController : ControllerBase
    {
        private readonly BabyNameContext _context;

        public ZodiacSignController(BabyNameContext context)
        {
            _context = context;
        }


        [HttpPost]
        public async Task<IActionResult> InsertZodiacSign([FromForm] ZodiacSign zodiacSign)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (zodiacSign.Image != null)
            {
                var relativePath = ImageHelper.SaveImageToFile(zodiacSign.Image, "Images/States");
                zodiacSign.ImageUrl = relativePath;
            }

            zodiacSign.Created = DateOnly.FromDateTime(DateTime.Now);

            _context.ZodiacSigns.Add(zodiacSign);
            await _context.SaveChangesAsync();

            return Ok(zodiacSign);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateState(int id, [FromForm] ZodiacSign zodiacSign)
        {
            var existingState = await _context.ZodiacSigns.FindAsync(id);
            if (existingState == null)
                return NotFound("State not found");

            existingState.Element = zodiacSign.Element;
            existingState.UserId = zodiacSign.UserId;
            existingState.Modified = DateOnly.FromDateTime(DateTime.Now);

            if (zodiacSign.Image != null)
            {
                if (!string.IsNullOrEmpty(existingState.ImageUrl))
                {
                    string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingState.ImageUrl);
                    if (System.IO.File.Exists(fullPath))
                        System.IO.File.Delete(fullPath);
                }

                var relativePath = ImageHelper.SaveImageToFile(zodiacSign.Image, "Images/States");
                existingState.ImageUrl = relativePath;
            }

            await _context.SaveChangesAsync();
            return Ok(existingState);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteZodiacSign(int id)
        {
            var zodiac = await _context.ZodiacSigns.FindAsync(id);
            if (zodiac == null)
                return NotFound();

            if (!string.IsNullOrEmpty(zodiac.ImageUrl))
            {
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", zodiac.ImageUrl);
                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }

            _context.ZodiacSigns.Remove(zodiac);
            await _context.SaveChangesAsync();

            return Ok("State deleted");
        }

        //Get all zodiac signs
       [HttpGet]
        public async Task<ActionResult<IEnumerable<ZodiacSign>>> GetAllZodiacSigns()
        {
            var signs = await _context.ZodiacSigns.ToListAsync();
            return Ok(signs);
        }

        //Get a zodiac sign by ID
       [HttpGet("{id}")]
        public async Task<ActionResult<ZodiacSign>> GetZodiacSignById(int id)
        {
            var sign = await _context.ZodiacSigns.FindAsync(id);
            if (sign == null) return NotFound();
            return Ok(sign);
        }

    }
}

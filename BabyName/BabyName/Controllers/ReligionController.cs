using BabyName.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BabyName.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin")] // Applied to the entire controller

    public class ReligionController : ControllerBase
    {
        private readonly BabyNameContext _context;

        public ReligionController(BabyNameContext context)
        {
            _context = context;
        }


        #region GetAllReligions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Religion>>> GetAllReligions()
        {
            //return await _context.Religions.ToListAsync();
            var religions = await _context.Religions
            .Include(r => r.User)
            .Select(r => new Religion
             {
             ReligionId = r.ReligionId,
             ReligionName = r.ReligionName,
             UserId = r.UserId,
             UserName = r.User != null ? r.User.UserName : "",
             Created = r.Created,
             Modified = r.Modified
             })
            .ToListAsync();
            return Ok(religions);
        }

        #endregion

        #region GetReligionById
        [HttpGet("{id}")]
        public async Task<ActionResult<Religion>> GetReligionById(int id)
        {
            var religion = await _context.Religions.FirstOrDefaultAsync(c => c.ReligionId == id);

            return religion == null ? NotFound() : Ok(religion);
        }
        #endregion

        #region DeleteReligionById
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReligionById(int id)
        {
            var religion = await _context.Religions.FindAsync(id);
            if (religion == null) return NotFound();
            _context.Religions.Remove(religion);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region InsertReligion
        [HttpPost]
        public async Task<IActionResult> InsertReligion(Religion religion)
        {
            religion.Created = DateOnly.FromDateTime(DateTime.Now);
            _context.Religions.Add(religion);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetReligionById), new { id = religion.UserId }, religion);
        }

        #endregion

        #region UpdateReligion
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReligion(int id, Religion religion)
        {
            if (id != religion.ReligionId) return BadRequest();
            religion.Modified = DateOnly.FromDateTime(DateTime.Now);
            _context.Entry(religion).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region CountReligion
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetReligionCount()
        {
            var count = await _context.Religions.CountAsync();
            return Ok(count);
        }
        #endregion

    }
}

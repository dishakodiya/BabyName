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

    public class ReligionsWeisNameController : ControllerBase
    {
        private readonly BabyNameContext _context;

        public ReligionsWeisNameController(BabyNameContext context)
        {
            _context = context;
        }

        #region GetAllReligionsWeisNames
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<ReligionsWeisName>>> GetAllReligionsWeisNames()
        //{
        //    return await _context.ReligionsWeisNames
        //        .Include(r => r.NameNavigation)
        //        .Include(r => r.ReligionNavigation)
        //        .Include(r => r.User)
        //        .ToListAsync();
        //}
        [HttpGet]
public async Task<ActionResult<IEnumerable<ReligionsWeisName>>> GetAllReligionsWeisNames()
{
    var result = await _context.ReligionsWeisNames
        .Include(r => r.NameNavigation)
        .Include(r => r.ReligionNavigation)
        .Include(r => r.User)
        .Select(r => new ReligionsWeisName
        {
            ReligionsWeisNamesId = r.ReligionsWeisNamesId,
            NameId = r.NameId,
            Name = r.Name,
            ReligionId = r.ReligionId,
            Religion = r.ReligionNavigation != null ? r.ReligionNavigation.ReligionName : "",
            UserId = r.UserId,
            UserName = r.User != null ? r.User.UserName : "",
            Created = r.Created,
            Modified = r.Modified
        })
        .ToListAsync();

    return Ok(result);
}
        #endregion

        #region GetReligionsWeisNameById
        [HttpGet("{id}")]
        public async Task<ActionResult<ReligionsWeisName>> GetReligionsWeisNameById(int id)
        {
            var item = await _context.ReligionsWeisNames
                .Include(r => r.NameNavigation)
                .Include(r => r.ReligionNavigation)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.ReligionsWeisNamesId == id);

            return item == null ? NotFound() : Ok(item);
        }
        #endregion

        #region CreateReligionsWeisName
        [HttpPost]
        public async Task<IActionResult> Create(ReligionsWeisName religionsWeisName)
        {
            religionsWeisName.Created = DateOnly.FromDateTime(DateTime.Now);
            _context.ReligionsWeisNames.Add(religionsWeisName);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetReligionsWeisNameById), new { id = religionsWeisName.ReligionsWeisNamesId }, religionsWeisName);
        }
        #endregion

        #region UpdateReligionsWeisName
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ReligionsWeisName religionsWeisName)
        {
            if (id != religionsWeisName.ReligionsWeisNamesId)
                return BadRequest();

            religionsWeisName.Modified = DateOnly.FromDateTime(DateTime.Now);
            _context.Entry(religionsWeisName).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.ReligionsWeisNames.Any(e => e.ReligionsWeisNamesId == id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }
        #endregion

        #region DeleteReligionsWeisName
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.ReligionsWeisNames.FindAsync(id);
            if (item == null)
                return NotFound();

            _context.ReligionsWeisNames.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion
    }
}

using BabyName.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BabyName.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin")] // Applied to the entire controller

    public class CategorieWeisNameController : ControllerBase
    {
        private readonly BabyNameContext _context;

        public CategorieWeisNameController(BabyNameContext context)
        {
            _context = context;
        }

        #region GetAllCategorieWeisNames
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategorieWeisName>>> GetAllCategorieWeisNames()
        {
            return await _context.CategorieWeisNames
                .Include(c => c.Category)
                .Include(c => c.NameNavigation)
                .Include(c => c.User)
                .Select(r => new CategorieWeisName
                {
                    CategorieWeisNamesId = r.CategorieWeisNamesId,
                    NameId = r.NameId,
                    Name = r.Name,
                    CategoryId = r.CategoryId,
                    CategoryName = r.CategoryName,
                    UserId = r.UserId,
                    UserName = r.User != null ? r.User.UserName : "",
                    Created = r.Created,
                    Modified = r.Modified
                })
                .ToListAsync();
        }
        #endregion

        #region GetCategorieWeisNameById
        [HttpGet("{id}")]
        public async Task<ActionResult<CategorieWeisName>> GetCategorieWeisNameById(int id)
        {
            var item = await _context.CategorieWeisNames
                .Include(c => c.Category)
                .Include(c => c.NameNavigation)
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CategorieWeisNamesId == id);

            return item == null ? NotFound() : Ok(item);
        }
        #endregion

        #region CreateCategorieWeisName
        [HttpPost]
        public async Task<IActionResult> Create(CategorieWeisName categorieWeisName)
        {
            categorieWeisName.Created = DateOnly.FromDateTime(DateTime.Now);
            _context.CategorieWeisNames.Add(categorieWeisName);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategorieWeisNameById), new { id = categorieWeisName.CategorieWeisNamesId }, categorieWeisName);
        }
        #endregion

        #region UpdateCategorieWeisName
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CategorieWeisName categorieWeisName)
        {
            if (id != categorieWeisName.CategorieWeisNamesId)
                return BadRequest();

            categorieWeisName.Modified = DateOnly.FromDateTime(DateTime.Now);
            _context.Entry(categorieWeisName).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.CategorieWeisNames.Any(e => e.CategorieWeisNamesId == id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }
        #endregion

        #region DeleteCategorieWeisName
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.CategorieWeisNames.FindAsync(id);
            if (item == null)
                return NotFound();

            _context.CategorieWeisNames.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion

        [HttpGet("dropdown/BabyName")]
        public async Task<IActionResult> GetBabyNameDropdown()
        {
            var babyname = await _context.BabyNames
                .Select(c => new BabyNameDropDownModel
                {
                    NameId = c.NameId,
                    Name = c.Name
                })
                .ToListAsync();

            return Ok(babyname); 
        }

    }
}

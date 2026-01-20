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
    public class CategorieController : ControllerBase
    {
        private readonly BabyNameContext _context;

        public CategorieController(BabyNameContext context)
        {
            _context = context;
        }

        #region GetAllCategories
        //[Authorize(Roles = "Visitor")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetAllCategories()
        {
            var categories = await _context.Categories
                .Include(c => c.User)
                .Select(c => new Category
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    UserId = c.UserId,
                    UserName = c.User != null ? c.User.UserName : "",
                    Created = c.Created,
                    Modified = c.Modified
                })
                .ToListAsync();

            return Ok(categories);
        }
        #endregion
        #region GetCategoryById
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategoryById(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);

            return category == null ? NotFound() : Ok(category);
        }


        #endregion

        #region InsertCategory
        [HttpPost]
        public async Task<IActionResult> InsertCategory(Category category)
        {
            category.Created = DateOnly.FromDateTime(DateTime.Now);
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            //return Ok();
            return CreatedAtAction(nameof(GetCategoryById), new { id = category.CategoryId }, category);
        }
        #endregion

        #region UpdateCategory
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, Category category)
        {
            if (id != category.CategoryId) return BadRequest();

            category.Modified = DateOnly.FromDateTime(DateTime.Now);
            _context.Entry(category).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region DeleteCategoryById
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoryById(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region UserDropDown
        //[HttpGet("dropdown/user")]
        //public async Task<ActionResult<IEnumerable<object>>> GetUser()
        //{
        //    return await _context.Users
        //        .Select(c => new { c.UserId,c.UserName })
        //        .ToListAsync();
        //}
        #endregion

        [HttpGet("dropdown/user")]
        public async Task<IActionResult> GetUserDropdown()
        {
            var users = await _context.Users
                .Select(u => new UserDropDownModel
                {
                    UserId = u.UserId,
                    UserName = u.UserName
                })
                .ToListAsync();

            return Ok(users); // must return a valid list
        }

        #region CountCategory
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetCategoryCount()
        {
            var count = await _context.Categories.CountAsync();
            return Ok(count);
        }
        #endregion

    }
}

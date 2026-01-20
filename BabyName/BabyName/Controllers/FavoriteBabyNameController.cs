using BabyName.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.EntityFrameworkCore;

namespace BabyName.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoriteBabyNameController : ControllerBase
    {
        private readonly BabyNameContext _context;

        public FavoriteBabyNameController(BabyNameContext context)
        {
            _context = context;
        }

        // Add a favorite
        [HttpPost("{userId}/{nameId}")]
        public async Task<IActionResult> AddFavorite(int userId, int nameId)
        {
            var exists = await _context.FavoriteBabyNames
                .AnyAsync(f => f.UserId == userId && f.NameId == nameId);

            if (exists)
                return BadRequest("Already favorited");

            var fav = new FavoriteBabyName
            {
                UserId = userId,
                NameId = nameId,
                Created = DateOnly.FromDateTime(DateTime.Now),
                Modified = DateOnly.FromDateTime(DateTime.Now)
            };

            _context.FavoriteBabyNames.Add(fav);
            await _context.SaveChangesAsync();

            return Ok(fav);
        }

        // Remove a favorite
        [HttpDelete("{userId}/{nameId}")]
        public async Task<IActionResult> RemoveFavorite(int userId, int nameId)
        {
            var fav = await _context.FavoriteBabyNames
                .FirstOrDefaultAsync(f => f.UserId == userId && f.NameId == nameId);

            if (fav == null)
                return NotFound();

            _context.FavoriteBabyNames.Remove(fav);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Get all favorites of a user (with CategoryList & ReligionList)
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetFavorites(int userId)
        {
            var favorites = await _context.FavoriteBabyNames
                .Where(f => f.UserId == userId)
                .Include(f => f.Name)
                    .ThenInclude(n => n.CategorieWeisNames)
                        .ThenInclude(cw => cw.Category)
                .Include(f => f.Name)
                    .ThenInclude(n => n.ReligionsWeisNames)
                        .ThenInclude(rw => rw.ReligionNavigation)
                .Select(f => new
                {
                    // Match the shape your frontend expects
                    NameId = f.Name.NameId,
                    Name = f.Name.Name,
                    Meaning = f.Name.Meaning,
                    GenderName = f.Name.GenderName,
                    CategoryName = f.Name.Category != null ? f.Name.Category.CategoryName : "",
                    Religion = f.Name.ReligionNavigation != null ? f.Name.ReligionNavigation.ReligionName : "",
                    UserId = f.Name.UserId,
                    UserName = f.Name.User != null ? f.Name.User.UserName : "",
                    Created = f.Name.Created,
                    Modified = f.Name.Modified,

                    // Lists from mapping tables
                    CategoryList = f.Name.CategorieWeisNames
                        .Select(cw => cw.Category.CategoryName)
                        .ToList(),

                    ReligionList = f.Name.ReligionsWeisNames
                        .Select(rw => rw.ReligionNavigation.ReligionName)
                        .ToList()
                })
                .ToListAsync();

            return Ok(favorites);
        }
    }
}





//using BabyName.Models;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using System;
//using Microsoft.EntityFrameworkCore;


//namespace BabyName.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class FavoriteBabyNameController : ControllerBase
//    {
//        private readonly BabyNameContext _context;

//        public FavoriteBabyNameController(BabyNameContext context)
//        {
//            _context = context;
//        }

//        // Add a favorite
//        [HttpPost("{userId}/{nameId}")]
//        public async Task<IActionResult> AddFavorite(int userId, int nameId)
//        {
//            // Check if already exists
//            var exists = await _context.FavoriteBabyNames
//                .AnyAsync(f => f.UserId == userId && f.NameId == nameId);

//            if (exists)
//                return BadRequest("Already favorited");

//            var fav = new FavoriteBabyName
//            {
//                UserId = userId,
//                NameId = nameId,
//                Created = DateOnly.FromDateTime(DateTime.Now),
//                Modified = DateOnly.FromDateTime(DateTime.Now)
//            };

//            _context.FavoriteBabyNames.Add(fav);
//            await _context.SaveChangesAsync();

//            return Ok(fav);
//        }

//        // Remove a favorite
//        [HttpDelete("{userId}/{nameId}")]
//        public async Task<IActionResult> RemoveFavorite(int userId, int nameId)
//        {
//            var fav = await _context.FavoriteBabyNames
//                .FirstOrDefaultAsync(f => f.UserId == userId && f.NameId == nameId);

//            if (fav == null)
//                return NotFound();

//            _context.FavoriteBabyNames.Remove(fav);
//            await _context.SaveChangesAsync();

//            return NoContent();
//        }

//        // Get all favorites of a user
//        [HttpGet("{userId}")]
//        public async Task<ActionResult<IEnumerable<BabyName.Models.BabyName>>> GetFavorites(int userId)
//        {
//            var favorites = await _context.FavoriteBabyNames
//                .Where(f => f.UserId == userId)
//                .Include(f => f.Name)   // join BabyName
//                .Select(f => f.Name!)
//                .ToListAsync();

//            return Ok(favorites);
//        }
//    }
//}





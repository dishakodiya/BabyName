using BabyName.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;

namespace BabyName.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin,user")] // Applied to the entire controller

    public class BabyNameController : ControllerBase
    {
        private readonly BabyNameContext _context;

        public BabyNameController(BabyNameContext context)
        {
            _context = context;
        }

        #region GetAllBabyNames
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<BabyName.Models.BabyName>>> GetAllBabyNames()
        //{
        //    var result = await _context.BabyNames
        //        .Include(b => b.ReligionNavigation)
        //        .Include(b => b.Category)
        //        .Include(b => b.User)
        //        .OrderByDescending(b => b.Created)   // ✅ sort here
        //        .Select(b => new BabyName.Models.BabyName
        //        {
        //            NameId = b.NameId,
        //            Name = b.Name,
        //            Meaning = b.Meaning,
        //            GenderName = b.GenderName,
        //            ReligionId = b.ReligionId,
        //            Religion = b.Religion,
        //            CategoryId = b.CategoryId,
        //            CategoryName = b.CategoryName,
        //            UserId = b.UserId,
        //            UserName = b.User != null ? b.User.UserName : "",
        //            Created = b.Created,
        //            Modified = b.Modified
        //        })
        //        .ToListAsync();

        //    return Ok(result);
        //}

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAllBabyNames()
        {
            var result = await _context.BabyNames
                .OrderByDescending(b => b.Created)
                .Select(b => new
                {
                    b.NameId,
                    b.Name,
                    b.Meaning,
                    b.GenderName,
                    Religion = b.ReligionNavigation.ReligionName,
                    CategoryName = b.Category.CategoryName,
                    b.UserId,
                    UserName = b.User != null ? b.User.UserName : "",
                    b.Created,
                    b.Modified,

                    ReligionList = b.ReligionsWeisNames
                        .Select(rw => rw.ReligionNavigation.ReligionName)
                        .ToList(),

                    CategoryList = b.CategorieWeisNames
                        .Select(cw => cw.Category.CategoryName)
                        .ToList()
                })
                .ToListAsync();

            return Ok(result);
        }
        #endregion

        #region GetBabyNameById
        [HttpGet("{id}")]
        public async Task<ActionResult<Models.BabyName>> GetBabyNameById(int id)
        {
            var babyname = await _context.BabyNames
                .Include(c => c.ReligionNavigation)
                .Include(c => c.Category)
                .FirstOrDefaultAsync(c => c.NameId == id);

            return babyname == null ? NotFound() : Ok(babyname);
        }

        #endregion

        #region InsertBabyName
        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Models.BabyName babyName, [FromHeader] int userId)
        {
            //if (!await IsAdmin(userId))
            //    return Unauthorized("Only admin users can add baby names.");

            babyName.Created = DateOnly.FromDateTime(DateTime.Now);
            _context.BabyNames.Add(babyName);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBabyNameById), new { id = babyName.NameId }, babyName);
        }
        #endregion

        #region UpdateBabyName
        [Authorize(Roles = "admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Models.BabyName babyName, [FromHeader] int userId)
        {
            //if (!await IsAdmin(userId))
            //    return Unauthorized("Only admin users can add baby names.");

            if (id != babyName.NameId) return BadRequest();
            babyName.Modified = DateOnly.FromDateTime(DateTime.Now);
            _context.Entry(babyName).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region DeleteBabyNameById
        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBabyNameById(int id, [FromHeader] int userId)
        {
            //if (!await IsAdmin(userId))
            //    return Unauthorized("Only admin users can add baby names.");

            var babyName = await _context.BabyNames.FindAsync(id);
            if (babyName == null) return NotFound();
            _context.BabyNames.Remove(babyName);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region filtersBabyNameByCategory
        // Get cities by filters (CountryId and StateId)
        [HttpGet("filterbyCategory")]
        public async Task<ActionResult<IEnumerable<Models.BabyName>>> FilterByCategory([FromQuery] int? CategoryId)
        {
            var query = _context.BabyNames
                    .Include(c => c.Category)
                    .Include(c => c.ReligionNavigation)
                    .AsQueryable();

            if (CategoryId.HasValue)
                query = query.Where(c => c.CategoryId == CategoryId);
            return await query.ToListAsync();
        }
        #endregion

        #region filtersBabyNameBy Religions 
        // Get cities by filters (CountryId and StateId)
        [HttpGet("filterbyReligion")]
        public async Task<ActionResult<IEnumerable<Models.BabyName>>> FilterByReligion([FromQuery] int? ReligionId)
        {
            var query = _context.BabyNames
                    .Include(c => c.Category)
                    .Include(c => c.ReligionNavigation)
                    .AsQueryable();

            if (ReligionId.HasValue)
                query = query.Where(c => c.ReligionId == ReligionId);

            return await query.ToListAsync();
        }
        #endregion

        #region filtersBabyNameByCategory and Religions 
        // Get cities by filters (CountryId and StateId)
        [HttpGet("filterbyCategoryandReligion")]
        public async Task<ActionResult<IEnumerable<Models.BabyName>>> FilterByCategoryAndReligion([FromQuery] int? CategoryId, [FromQuery] int? ReligionId)
        {
            var query = _context.BabyNames
                    .Include(c => c.Category)
                    .Include(c => c.ReligionNavigation)
                    .AsQueryable();

            if (CategoryId.HasValue)
                query = query.Where(c => c.CategoryId == CategoryId);

            if (ReligionId.HasValue)
                query = query.Where(c => c.ReligionId == ReligionId);

            return await query.ToListAsync();
        }
        #endregion

        #region FilterBabyNamesByGender
        [HttpGet("filterbyGendr")]
        public async Task<ActionResult<IEnumerable<Models.BabyName>>> FilterByGender([FromQuery] string? GenderName)
        {
            var query = _context.BabyNames
                .Include(c => c.Category)
                .Include(c => c.ReligionNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(GenderName))
                query = query.Where(c => c.GenderName != null && c.GenderName.ToLower() == GenderName.ToLower());

            return await query.ToListAsync();
        }
        #endregion

        #region FilterBabyNamesByStartingLetter
        [HttpGet("filterbyStartingLetter")]
        public async Task<ActionResult<IEnumerable<Models.BabyName>>> FilterByStartingLetter([FromQuery] string? letter)
        {
            var query = _context.BabyNames
                .Include(c => c.Category)
                .Include(c => c.ReligionNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(letter))
            {
                letter = letter.ToUpper();
                query = query.Where(c => c.Name != null && c.Name.StartsWith(letter));
            }

            return await query.ToListAsync();
        }
        #endregion

        #region FilterBabyNamesByFirstoneLetter
        [HttpGet("filterbyFirstoneLetter")]
        public async Task<ActionResult<IEnumerable<Models.BabyName>>> FilterByFirstoneLetter([FromQuery] string? letter)
        {
            if (string.IsNullOrWhiteSpace(letter) || letter.Length != 1)
                return BadRequest("Please provide exactly one letter.");

            var firstLetter = letter.ToUpper();

            var query = _context.BabyNames
                .Include(c => c.Category)
                .Include(c => c.ReligionNavigation)
                .Where(c => c.Name != null && c.Name.StartsWith(firstLetter));

            return await query.ToListAsync();
        }
        #endregion

        //#region filterby Category and Religion and gender charcterFilterBabyNamesByFirstoneLetter

        //[HttpGet("filterbyCategoryAndReligionAndGenderCharacter")]
        //public async Task<ActionResult<IEnumerable<Models.BabyName>>> FilterByCategoryAndReligionandGender([FromQuery] int? CategoryId, [FromQuery] int? ReligionId, [FromQuery] string? GenderName, [FromQuery] string? letter)
        //{
        //    var query = _context.BabyNames
        //            .Include(c => c.Category)
        //            .Include(c => c.ReligionNavigation)
        //            .AsQueryable();

        //    if (CategoryId.HasValue)
        //        query = query.Where(c => c.CategoryId == CategoryId);

        //    if (ReligionId.HasValue)
        //        query = query.Where(c => c.ReligionId == ReligionId);

        //    if (!string.IsNullOrWhiteSpace(GenderName))
        //        query = query.Where(c => c.GenderName != null && c.GenderName.ToLower() == GenderName.ToLower());

        //    if (!string.IsNullOrWhiteSpace(letter))
        //    {
        //        letter = letter.ToUpper();
        //        query = query.Where(c => c.Name != null && c.Name.StartsWith(letter));
        //    }

        //    return await query.ToListAsync();
        //}
        //#endregion



        [HttpGet("filterbyCategoryAndReligionAndGenderCharacter")]
        public async Task<ActionResult<IEnumerable<object>>> FilterByCategoryAndReligionandGender(
         [FromQuery] int? CategoryId,
         [FromQuery] int? ReligionId,
         [FromQuery] string? GenderName,
         [FromQuery] string? letter)
        {
            var query = _context.BabyNames
                .Include(b => b.Category)
                .Include(b => b.ReligionNavigation)
                .Include(b => b.CategorieWeisNames).ThenInclude(cw => cw.Category)
                .Include(b => b.ReligionsWeisNames).ThenInclude(rw => rw.ReligionNavigation)
                .AsQueryable();

            //  Category filter 
            if (CategoryId.HasValue)
            {
                query = query.Where(b =>
                    b.CategoryId == CategoryId ||
                    b.CategorieWeisNames.Any(cw => cw.CategoryId == CategoryId)
                );
            }

            //  Religion filter 
            if (ReligionId.HasValue)
            {
                query = query.Where(b =>
                    b.ReligionId == ReligionId ||
                    b.ReligionsWeisNames.Any(rw => rw.ReligionId == ReligionId)
                );
            }

            //  Gender filter
            if (!string.IsNullOrWhiteSpace(GenderName))
            {
                query = query.Where(b => b.GenderName.ToLower() == GenderName.ToLower());
            }

            //  First letter filter
            if (!string.IsNullOrWhiteSpace(letter))
            {
                letter = letter.ToUpper();
                query = query.Where(b => b.Name.StartsWith(letter));
            }

            // Return required fields
            var result = await query.Select(b => new
            {
                b.NameId,
                b.Name,
                b.Meaning,
                b.GenderName,
                Religion = b.ReligionNavigation.ReligionName,
                CategoryName = b.Category.CategoryName,

                ReligionList = b.ReligionsWeisNames
                    .Select(rw => rw.ReligionNavigation.ReligionName)
                    .ToList(),

                CategoryList = b.CategorieWeisNames
                    .Select(cw => cw.Category.CategoryName)
                    .ToList()
            }).ToListAsync();

            return Ok(result);
        }



        #region CountBabyNames
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetBabyNameCount()
        {
            var count = await _context.BabyNames.CountAsync();
            return Ok(count);
        }
        #endregion

        #region dropdown

        [HttpGet("dropdown/Category")]
        public async Task<IActionResult> GetCategoryDropdown()
        {
            var categories = await _context.Categories
                .Select(c => new CategoryDropDownModel
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName
                })
                .ToListAsync();

            return Ok(categories); // must return a valid list
        }


        [HttpGet("dropdown/Religion")]
        public async Task<IActionResult> GetReligionDropdown()
        {
            var religions = await _context.Religions
                .Select(r => new ReligionDropDownModel
                {
                    ReligionId = r.ReligionId,
                    ReligionName = r.ReligionName
                })
                .ToListAsync();

            return Ok(religions); // must return a valid list
        }
        #endregion

    }
}

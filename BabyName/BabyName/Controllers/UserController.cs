using BabyName.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Numerics;
using System.Security.Claims;
using System.Text;


namespace BabyName.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UserController : ControllerBase
    {
        private readonly BabyNameContext _context;
        private readonly IConfiguration _configuration;

        public UserController(BabyNameContext context , IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;

        }

        // Generate Token with Role & Expiry from appsettings.json
        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserId", user.UserId.ToString()),   

            };

            var expiryMinutes = Convert.ToDouble(jwtSettings["TokenExpiryMinutes"]);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        //LOGIN API
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User loginUser)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == loginUser.UserName && u.Password == loginUser.Password && u.Role ==loginUser.Role);

            if (user == null)
                return Unauthorized(new { message = "Invalid username or password" });

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token,
                user = new { user.UserId, user.UserName, user.Role }
            });
        }

        #region GetAllUser
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 5;

            var query = _context.Users.AsQueryable();

            int totalRecords = await query.CountAsync();

            var data = await query
                .OrderBy(u => u.UserId) // ✅ Always order for pagination consistency
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new
                {
                    u.UserId,
                    u.UserName,
                    u.Role,
                    u.Password,
                    u.Created,
                    u.Modified
                })
                .ToListAsync();

            var response = new
            {
                Data = data,
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
            };

            return Ok(response);
        }

        #endregion

        #region GetByUserId
        //[HttpGet("{id}")]
        //public IActionResult GetUserById(int id)
        //{
        //    var Doctor = _context.Users.Find(id);
        //    if (Doctor == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(Doctor);
        //}
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(c => c.UserId == id);

            return user == null ? NotFound() : Ok(user);
        }
        #endregion

        #region DeleteUserById
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region InsertUser
        //[HttpPost("single")]
        //public IActionResult InsertUser([FromBody] User user)
        //{
        //    _context.Users.Add(user);
        //    _context.SaveChanges();
        //    return NoContent();
        //}

        [HttpPost]
        public async Task<IActionResult> InsertUser(User user)
        {
            user.Created = DateOnly.FromDateTime(DateTime.Now);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUserById), new { id = user.UserId }, user);
        }
        #endregion



        #region CountUser
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetUserCount()
        {
            var count = await _context.Users.CountAsync();
            return Ok(count);
        }
        #endregion


  
        #region UpdateUser
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, User user)
        {
            if (id != user.UserId) return BadRequest();

            user.Modified = DateOnly.FromDateTime(DateTime.Now);
            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion


        //#region InsertMultipleUsers
        //[HttpPost("Multi")]
        //public IActionResult InsertMultipleUsers([FromBody] List<User> users)
        //{
        //    _context.Users.AddRange(users);
        //    _context.SaveChanges();
        //    return NoContent();
        //}
    }
}

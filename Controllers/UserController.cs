using Microsoft.AspNetCore.Mvc;
using ClothingStore.Api.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
// using Microsoft.AspNetCore.Mvc;
// using ClothingStore.Api.Models;
// using Microsoft.EntityFrameworkCore;
// using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Security.Claims;
namespace Authen.Api.Controllers

{

    [ApiController]
    [Route("api/[Controller]")]
    public class UserController : ControllerBase
    {
        private readonly ClothingstoreContext _context;

        private readonly IConfiguration _configuration;
        public UserController(ClothingstoreContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        [HttpGet]
        public async Task<IActionResult> GetUser()
        {
            return Ok(await _context.Users.ToListAsync());
        }
    [HttpPost("register")]
    public async Task<IActionResult> Register(User data)
    {
        if (await _context.Users.AnyAsync(u => u.Account == data.Account))
            return Conflict("Account already exists");

        var user = new User
        {
            Name = data.Name,
            Account = data.Account,
            Password = BCrypt.Net.BCrypt.HashPassword(data.Password),
            Role = data.Role ?? "User" // mặc định User nếu không truyền
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Tạo JWT token
        var token = GenerateJwtToken(user);

        return Ok(new
        {
            user.Id,
            user.Name,
            user.Account,
            user.Role,
            Token = token
        });
    }
    public class LoginDto
{
        public string Account { get; set; }
    public string Password { get; set; }
    }
    // Login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto data)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Account == data.Account);
        if (user == null)
            return Unauthorized("Account not found");

        if (!BCrypt.Net.BCrypt.Verify(data.Password, user.Password))
            return Unauthorized("Invalid password");

        var token = GenerateJwtToken(user);

        return Ok(new
        {
            user.Id,
            user.Name,
            user.Account,
            user.Role,
            Token = token
        });
    }

    // Generate JWT token có role
    private string GenerateJwtToken(User user)
    {
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
        var tokenHandler = new JwtSecurityTokenHandler();

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Account),
            new Claim(ClaimTypes.Role, user.Role) // thêm role
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["Jwt:ExpiresInMinutes"])),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }


        [HttpPut]
        public async Task<IActionResult> UpdateUser(User data, int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound("User not found");


            if (user.Account != data.Account &&
                await _context.Users.AnyAsync(u => u.Account == data.Account))
            {
                return Conflict("Account already exists");
            }

            user.Name = data.Name;
            user.Account = data.Account;

            if (!string.IsNullOrEmpty(data.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(data.Password);
            }

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok(new { user.Id, user.Name, user.Account });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound("User not found");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User deleted successfully" });
        }

    }

}

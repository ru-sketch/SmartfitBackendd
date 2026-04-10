using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartFITBackend.Data;
using SmartFITBackend.Model;
namespace SmartFITBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        public readonly ApplicationDbContext _context;
        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Users user)
        {
            if (user == null)
            {
                return BadRequest(new { Message = "Invalid user data." });
            }
            // Check if the email already exists
            var existingUserWithContactNumber = await _context.Users.FirstOrDefaultAsync(u => u.ContactNumber == user.ContactNumber);
            if (existingUserWithContactNumber != null)
            {
                return Conflict(new { Message = "Contact number already in use." });
            }

            //if(user.ContactNumber.ToString().Length != 10)
            //{
            //    return BadRequest(new { Message = "Contact number must be exactly 10 digits." });
            //}

            var existingUserWithEmail = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
            if (existingUserWithEmail != null)
            {
                return Conflict(new { Message = "Email already in use." });
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var UserSignup = new SignUps
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                ContactNumber = user.ContactNumber,
                Password = user.Password,
                CreatedAt = user.CreatedAt
            };

            _context.SignUps.Add(UserSignup);
            await _context.SaveChangesAsync();
            return Ok(new { UserID = user.UserId, Message = "User registered successfully." });
        }

        [HttpDelete("deleteAccount/{userid}")]
        public async Task<IActionResult> DeleteAccount(int userid)
        {
            var user = await _context.Users.FindAsync(userid);
            if (user == null)
            {
                return NotFound(new { Message = "User not found." });
            }
            var recycleBinEntry = new DeleteUserAccounts
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                ContactNumber = user.ContactNumber,
                AccountCreatedAt = user.CreatedAt,
                Gender = user.Gender,
                DeletedAt = DateTime.Now
            };
            _context.Users.Remove(user);
            _context.DeleteUserAccounts.Add(recycleBinEntry);

            await _context.SaveChangesAsync();
            return Ok(new { Message = "User account deleted successfully." });
        }
    }
}

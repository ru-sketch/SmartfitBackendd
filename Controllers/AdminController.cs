using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartFITBackend.Data;
using SmartFITBackend.Model;
namespace SmartFITBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= DASHBOARD SUMMARY =================
        // Best API for Admin Dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var totalUsers = await _context.Users.CountAsync();

            var maleUsers = await _context.Users
                .CountAsync(u => u.Gender != null && u.Gender.ToLower() == "male");

            var femaleUsers = await _context.Users
                .CountAsync(u => u.Gender != null && u.Gender.ToLower() == "female");

            var cutUsers = await _context.Users
                .CountAsync(u => u.Goal != null && u.Goal.ToLower() == "cut");

            var bulkUsers = await _context.Users
                .CountAsync(u => u.Goal != null && u.Goal.ToLower() == "bulk");

            var TotalUserList = await _context.Users.ToListAsync();
            var cutUserList = TotalUserList.Where(u => u.Goal != null && u.Goal.ToLower() == "cut").ToList();
            var bulkUserList = TotalUserList.Where(u => u.Goal != null && u.Goal.ToLower() == "bulk").ToList();
            var maleUserList = TotalUserList.Where(u => u.Gender != null && u.Gender.ToLower() == "male").ToList();
            var femaleUserList = TotalUserList.Where(u => u.Gender != null && u.Gender.ToLower() == "female").ToList();

            double malePercentage = totalUsers == 0
? 0
                : (double)maleUsers / totalUsers * 100;

            double femalePercentage = totalUsers == 0
                ? 0
                : (double)femaleUsers / totalUsers * 100;

            double cutUserPercentage = totalUsers == 0
                ? 0
                : (double)cutUsers / totalUsers * 100;

            double bulkUserPercentage = totalUsers == 0
                ? 0
                : (double)bulkUsers / totalUsers * 100;

            return Ok(new
            {
                totalUsers,
                cutUsers,
                maleUserList,
                femaleUserList,
                cutUserList,
                bulkUserList,
                bulkUsers,
                maleUsers,
                femaleUsers,
                malePercentage,
                femalePercentage
            });

        }


        [HttpGet("monthly-registrations")]
        public async Task<IActionResult> GetMonthlyRegistrations()
        {
            var data = _context.Users
        .GroupBy(u => new { u.CreatedAt.Year, u.CreatedAt.Month })
        .Select(g => new
        {
            Month = g.Key.Month,
            TotalUsers = g.Count()
        })
        .OrderBy(x => x.Month)
        .ToList();

            return Ok(data);
        }

        [HttpGet("monthly-signups")]
        public async Task<IActionResult> GetMonthlySignups()
        {
            var data = _context.SignUps
        .GroupBy(u => new { u.CreatedAt.Year, u.CreatedAt.Month })
        .Select(g => new
        {
            Month = g.Key.Month,
            TotalSignups = g.Count()
        })
        .OrderBy(x => x.Month)
        .ToList();

            return Ok(data);
        }

        // ================= GET ALL USERS (SAFE) =================
        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            var users = _context.Users
                .Select(u => new
                {
                    u.UserId,
                    u.UserName,
                    u.Email,
                    u.ContactNumber,
                    u.PlanActive
                }).ToList();
            return Ok(new
            {
                totalUsers = users.Count,
                users
            });
        }
        [HttpGet("userDetails/{userid}")]
        public IActionResult GetUserDetails(int userid)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == userid);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(new
            {
                user.UserId,
                user.UserName,
                user.Email,
                user.ContactNumber,
                user.CreatedAt,
                user.PlanActive,
                user.Gender,
                user.Goal
            });
        }

        [HttpGet("deleted-accounts")]
        public IActionResult GetDeletedAccounts()
        {
            var deletedAccounts = _context.DeleteUserAccounts
                .Select(d => new
                {
                    d.UserId,
                    d.UserName,
                    d.Email,
                    d.ContactNumber,
                    d.AccountCreatedAt,
                    d.Gender,
                    d.DeletedAccountId,
                    d.DeletedAt
                }).ToList();

            return Ok(new { TotalDeletedAccounts = deletedAccounts.Count, deletedAccounts });
        }

        [HttpGet("deleted-account-details/{userid}")]
        public IActionResult GetDeletedAccountDetails(int userid)
        {
            var deletedAccount = _context.DeleteUserAccounts
                .FirstOrDefault(d => d.UserId == userid);
            if (deletedAccount == null)
            {
                return NotFound(new { message = "Deleted account not found" });
            }
            return Ok(new
            {
                deletedAccount.UserId,
                deletedAccount.UserName,
                deletedAccount.Email,
                deletedAccount.ContactNumber,
                deletedAccount.AccountCreatedAt,
                deletedAccount.Gender,
                deletedAccount.DeletedAccountId,
                deletedAccount.DeletedAt
            });
        }

        [HttpGet("getSignups")]
        public IActionResult GetSignups()
        {
            var signups = _context.SignUps
                .Select(s => new
                {
                    s.UserId,
                    s.UserName,
                    s.Email,
                    s.ContactNumber,
                    s.Password
                }).ToList();
            return Ok(new { TotalSignups = signups.Count, signups });
        }

        [HttpPost("login")]
        public IActionResult AdminLogin([FromBody] Admins request)
        {
            // For demonstration, using hardcoded credentials. In production, use a secure method.
            var Admin = _context.Admins.FirstOrDefault(a => a.AdminName == request.AdminName && a.Password == request.Password);
            if (Admin == null)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }
            return Ok(new { message = "Login successful", Admin.AdminName,Admin.AdminId,Admin.Email});
        }
    }
}

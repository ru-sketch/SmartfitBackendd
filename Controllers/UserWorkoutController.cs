using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartFITBackend.Data;
using SmartFITBackend.Model;
namespace SmartFITBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserWorkoutController(ApplicationDbContext context) : ControllerBase
    {
        private readonly ApplicationDbContext _context = context;

        [HttpPost("GeneratePlan/{userid}")]
        public IActionResult GenerateWorkoutPlan(int userid, [FromBody] UserWorkoutPlans userWorkoutPlans)
        {
            var user = _context.Users.FirstOrDefault(u => userid == u.UserId);

            if (user == null)
            {
                return NotFound(new { Message = "User not found or user not logged in." });
            }

            // Get workout template based on goal
            var workouts = _context.WorkoutExercises
                            .Where(w => w.Goal == userWorkoutPlans.Goal)
                            .ToList();

            if (!workouts.Any())
            {
                return NotFound(new { Message = "No workout template found for this goal." });
            }

            foreach (var workout in workouts)
            {

                _context.UserWorkoutPlans.RemoveRange(_context.UserWorkoutPlans.Where(p => p.UserId == userid));

                var userPlan = new UserWorkoutPlans
                {
                    UserId = userid,
                    Goal = userWorkoutPlans.Goal,
                    DurationInMonths = userWorkoutPlans.DurationInMonths,
                    Day = workout.Day,
                    PlanJson = workout.PlanJson,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddMonths(userWorkoutPlans.DurationInMonths),
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.UserWorkoutPlans.Add(userPlan);
            }
            _context.SaveChanges();
            var userWorkoutPlan = _context.UserWorkoutPlans.FirstOrDefault(u => u.UserId == user.UserId);
            user.Goal = userWorkoutPlan.Goal;
            user.PlanActive = true;
            _context.SaveChanges();

            return Ok(new { message = "Workout plan generated successfully." });
        }

        [HttpGet("GetWorkout/{userid}")]
        public IActionResult GetWorkoutPlan(int userid)
        {
            var user = _context.Users.FirstOrDefault(u => userid == u.UserId);
            if (user == null)
            {
                return NotFound(new { Message = "User not found or user not logged in." });
            }
            var userWorkoutPlan = _context.UserWorkoutPlans.FirstOrDefault(u => u.UserId == user.UserId);
            if (userWorkoutPlan == null)
            {
                return NotFound(new { Message = "No active workout plan found for this user." });
            }
            return Ok(userWorkoutPlan);
        }
    }
}

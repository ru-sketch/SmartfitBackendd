using Microsoft.EntityFrameworkCore;
using SmartFITBackend.Model;

namespace SmartFITBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options){}

        public DbSet<Users> Users { get; set; }
        public DbSet<UserWorkoutPlans> UserWorkoutPlans { get; set; }
        public DbSet<WorkoutExercises> WorkoutExercises { get; set; }
        public DbSet<DeleteUserAccounts> DeleteUserAccounts { get; set; }
        public DbSet<Admins> Admins { get; set; }
        public DbSet<SignUps> SignUps { get; set; }
    }
}

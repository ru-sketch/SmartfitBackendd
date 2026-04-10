using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography.Pkcs;

namespace SmartFITBackend.Model
{
    public class UserWorkoutPlans
    {
        [Key]public int UserWorkoutPlanId { get; set; }
        public int UserId { get; set; }
        [AllowNull]public string Day {get; set; } = string.Empty;
        [AllowNull]public string PlanJson { get; set; } = string.Empty;
        [MaxLength(8)]public string? Goal { get; set; }
        public int DurationInMonths { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

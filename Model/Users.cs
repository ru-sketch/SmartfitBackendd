using System.ComponentModel.DataAnnotations;

namespace SmartFITBackend.Model
{
    public class Users
    {
        [Key]public int UserId { get; set; }
        [Required,MaxLength(50)] public string? UserName { get; set; }
        [Required,MaxLength(255)] public string? Email { get; set; }
        [Required] public int ContactNumber { get; set; }
        [Required, MaxLength(9)] public string? Password { get; set; }
        [Required] public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool PlanActive { get; set; } = false;
        [Required] public string? Gender { get; set; }
        public string ? Goal { get; set; } = "Not specified";
    }
}

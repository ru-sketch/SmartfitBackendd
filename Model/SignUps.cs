using System.ComponentModel.DataAnnotations;

namespace SmartFITBackend.Model
{
    public class SignUps
    {
        [Key]public int SignupId { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public int ContactNumber { get; set; }
        public string? Password { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}

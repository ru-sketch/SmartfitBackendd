using System.ComponentModel.DataAnnotations;

namespace SmartFITBackend.Model
{
    public class Admins
    {
        [Key]public string? AdminId { get; set; }
        public string? AdminName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}

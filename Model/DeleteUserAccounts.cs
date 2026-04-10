using System.ComponentModel.DataAnnotations;
using System.Data;

namespace SmartFITBackend.Model
{
    public class DeleteUserAccounts
    {
        [Key]public int DeletedAccountId { get; set; }
        public int UserId { get; set; }
        public DateTime DeletedAt { get; set; } = DateTime.Now;
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public int ContactNumber { get; set; }
        public DateTime AccountCreatedAt { get; set; }
        public string? Gender { get; set; }
       
    }
}

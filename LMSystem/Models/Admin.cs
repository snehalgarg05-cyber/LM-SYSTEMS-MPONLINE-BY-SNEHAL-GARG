using System.ComponentModel.DataAnnotations;

namespace LMSystem.Models
{
    public class Admin
    {
        public int AdminId { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        // SHA-256 hex hash of the password. Never store plaintext passwords.
        [Required]
        [StringLength(64)]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;
    }
}

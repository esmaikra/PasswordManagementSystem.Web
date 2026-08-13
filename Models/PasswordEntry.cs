using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PasswordManagementSystem.Web.Models
{
    public class PasswordEntry
    {
        public int Id { get; set; }


        [ForeignKey(nameof(Company))]
        public int CompanyId { get; set; }

        public Company? Company { get; set; }


        [Required]
        [MaxLength(100)]
        public string PlatformName { get; set; } = string.Empty;


        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;


        [Required]
        public string Password { get; set; } = string.Empty;


        [MaxLength(250)]
        public string? Url { get; set; }


        [MaxLength(250)]
        public string? Description { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.Now;


        public DateTime? UpdatedAt { get; set; }
    }
}
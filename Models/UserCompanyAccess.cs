using System.ComponentModel.DataAnnotations.Schema;

namespace PasswordManagementSystem.Web.Models
{
    public class UserCompanyAccess
    {
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [ForeignKey(nameof(Company))]
        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;
    }
}
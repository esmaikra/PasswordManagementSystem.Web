using Microsoft.EntityFrameworkCore;
using PasswordManagementSystem.Web.Models;

namespace PasswordManagementSystem.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        public DbSet<Role> Roles { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Company> Companies { get; set; }

        public DbSet<UserCompanyAccess> UserCompanyAccesses { get; set; }

        public DbSet<PasswordEntry> PasswordEntries { get; set; }

        public DbSet<Log> Logs { get; set; }
    }
}
using Microsoft.EntityFrameworkCore;
using UserRegistrationSystem.Models;

namespace UserRegistrationSystem.DataAccessLayer
{
    public class UserDetailDbContext : DbContext
    {
        public DbSet<UserDetail> UserDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(local);Database=UserRegistrationDB;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
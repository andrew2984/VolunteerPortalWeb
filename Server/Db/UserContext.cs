using Microsoft.EntityFrameworkCore;
using VolunteerPortal.Shared;

namespace VolunteerPortal.Server.UsersContextModel
{
    public class UserContext : DbContext
    {
        protected readonly IConfiguration Configuration;

        public UserContext(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(Configuration.GetConnectionString("UserDB"));
        }

        public DbSet<Event> Events { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<LoginContext> LoginContexts { get; set; }
    }
}

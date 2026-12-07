using Microsoft.EntityFrameworkCore;

namespace Give_aid.Models
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Partner> Partners { get; set; }
        public DbSet<NGO> NGOs { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Cause> Causes { get; set; }
        public DbSet<AboutUs> WebsiteInfo { get; set; }
        public DbSet<Help> Helps { get; set; }
        public DbSet<EventNgo> Events { get; set; }
        public DbSet<Gallery> Galleries { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }

    }
}

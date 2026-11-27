using Microsoft.EntityFrameworkCore;
using Model;

namespace FinanceTracker.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>(e =>
            {
                e.ToTable("Users");
                e.HasKey(x => x.ID);
                e.Property(x => x.Name).IsRequired().HasMaxLength(50);
                e.Property(x => x.Email).IsRequired().HasMaxLength(254);
                e.Property(x => x.PasswordHash).IsRequired().HasMaxLength(200);
                e.Property(x => x.Plan).IsRequired().HasMaxLength(20);
                e.HasIndex(x => x.Email).IsUnique();   
            });
            base.OnModelCreating(b);
        }
    }
}

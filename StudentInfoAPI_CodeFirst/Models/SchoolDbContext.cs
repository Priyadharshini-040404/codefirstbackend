using Microsoft.EntityFrameworkCore;

namespace StudentInfoAPI_CodeFirst.Models
{
    public class SchooldbContext : DbContext
    {
        public SchooldbContext(DbContextOptions<SchooldbContext> options)
            : base(options)
        {
        }

        // New table
        public DbSet<UserNew> UsersNew { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserNew>()
    .HasKey(u => u.UserId);

            modelBuilder.Entity<UserNew>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<UserNew>()
                .Property(u => u.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<UserNew>()
                .Property(u => u.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<UserNew>()
                .HasCheckConstraint("CK_UsersNew_Role", "Role IN ('Teacher','Student')");
        }
    }
}

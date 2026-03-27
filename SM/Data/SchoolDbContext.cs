using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SM.Models;

namespace SM.Data
{
    public class SchoolDbContext(DbContextOptions<SchoolDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Mark> Marks { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Mark>()
                .HasOne(m => m.Student)
                .WithMany()
                .HasForeignKey(m => m.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Mark>()
                .HasOne(m => m.AssignedBy)
                .WithMany()
                .HasForeignKey(m => m.AssignedById)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}

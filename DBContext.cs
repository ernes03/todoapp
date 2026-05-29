using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using todobackendapp.Models;

namespace todobackendapp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItemModel> Tasks => Set<TaskItemModel>();
        public DbSet<TaskStatusModel> TaskStatus => Set<TaskStatusModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItemModel>()
                .HasOne(t => t.TaskStatus)
                .WithMany(s => s.Tasks)
                .HasForeignKey(t => t.TaskStatusId)
                .HasPrincipalKey(s => s.TaskStatusId);
        }
    }
}
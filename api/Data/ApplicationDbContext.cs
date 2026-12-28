using JobApplicationTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Api.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.HasKey(application => application.Id);
            entity.Property(application => application.Company).IsRequired().HasMaxLength(100);
            entity.Property(application => application.Role).IsRequired().HasMaxLength(100);
            entity.Property(application => application.Status).IsRequired();
            entity.Property(application => application.AppliedDate).IsRequired();
            entity.Property(application => application.Notes).HasMaxLength(2000);
        });
    }
}

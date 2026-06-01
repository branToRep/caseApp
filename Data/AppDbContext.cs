using Microsoft.EntityFrameworkCore;
using caseApp.Models;

namespace caseApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }
    
    public DbSet<Client> Clients { get; set; }
    public DbSet<Case> Cases { get; set; }
    public DbSet<Request> Requests { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>()
            .HasIndex(c => c.Email)
            .IsUnique();
            
        modelBuilder.Entity<Case>()
            .HasOne(c => c.Client)
            .WithMany(c => c.Cases)
            .OnDelete(DeleteBehavior.Cascade);
            
        modelBuilder.Entity<Request>()
            .HasOne(r => r.Case)
            .WithMany(c => c.Requests)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
using AssignmentOne.JWT;
using AssignmentOne.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AssignmentOne.Database;

public class AppDbContext : IdentityDbContext<JwtIdentity>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
    
    // Model Registration
    public DbSet<Category> Categories { get; set; }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AssignmentOne.Database;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        
        // Use your actual connection string here
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=AssignmentOneDb;Trusted_Connection=True;");

        return new AppDbContext(optionsBuilder.Options);
    }
}
// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Infrastructure/Persistence/AppDbContextFactory.cs

using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HabitTracker.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        
        // This is strictly used for 'dotnet ef migrations add' at design-time
        optionsBuilder.UseNpgsql("Host=localhost;Database=habit_tracker_dev;Username=postgres;Password=password");

        return new AppDbContext(optionsBuilder.Options);
    }
}

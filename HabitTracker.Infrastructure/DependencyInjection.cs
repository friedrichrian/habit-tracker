// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Infrastructure/DependencyInjection.cs

using HabitTracker.Application.Common.Interfaces;
using HabitTracker.Domain.Interfaces;
using HabitTracker.Infrastructure.Persistence;
using HabitTracker.Infrastructure.Persistence.Repositories;
using HabitTracker.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HabitTracker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}

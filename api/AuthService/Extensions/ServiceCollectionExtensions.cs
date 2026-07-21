using AuthService.Data;
using AuthService.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Connection string 'Database' not found.");

        services.AddDbContext<AuthDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<AuthRepository>(sp => new AuthRepository(sp.GetRequiredService<AuthDbContext>()));
        
        services.AddScoped<Services.AuthService>();

        return services;
    }
}

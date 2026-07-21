using HttpGateway.Services;
using HttpGateway.Protos;
using Microsoft.AspNetCore.Authentication.Cookies;
using StackExchange.Redis;

namespace HttpGateway.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGatewayGrpcClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddGrpcClient<AuthServiceGrpc.AuthServiceGrpcClient>(options =>
        {
            var authServiceUrl = configuration["Services:AuthService:Url"]
                ?? throw new InvalidOperationException("'Services:AuthService:Url' not found.");
            options.Address = new Uri(authServiceUrl);
        });

        return services;
    }

    public static IServiceCollection AddSessionServices(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConnection = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Connection string 'Redis' not found.");

        services.AddSingleton<IConnectionMultiplexer>(
            ConnectionMultiplexer.Connect(redisConnection));

        services.AddScoped<ITicketStore, RedisTicketStore>();

        return services;
    }

    public static IServiceCollection AddAuthenticationServices(this IServiceCollection services)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/auth/login";
                options.LogoutPath = "/auth/logout";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
                options.SlidingExpiration = true;
                options.Cookie.Name = "ChatDemo.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.SessionStore = services.BuildServiceProvider().GetRequiredService<ITicketStore>();
            });

        return services;
    }
}

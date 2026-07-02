using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RoboteasyChat.Infrastructure.Persistence;
using RoboteasyChat.Infrastructure.Realtime;
using RoboteasyChat.Infrastructure.Security;

namespace RoboteasyChat.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ChatDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));

        services.AddScoped<IChatDbContext>(provider => provider.GetRequiredService<ChatDbContext>());

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IChatNotifier, SignalRChatNotifier>();

        services.AddSignalR();

        return services;
    }
}

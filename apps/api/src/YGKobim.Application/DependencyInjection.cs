using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using YGKobim.Application.Auth;
using YGKobim.Application.Businesses;
using YGKobim.Application.Users;

namespace YGKobim.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton(new SessionSettings());
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<AuthService>();
        services.AddScoped<UserService>();
        services.AddScoped<BusinessService>();

        return services;
    }
}

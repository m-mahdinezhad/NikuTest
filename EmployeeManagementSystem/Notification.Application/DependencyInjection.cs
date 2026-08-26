using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Notification.Application.Behaviors;
using Notification.Application.Services;

namespace Notification.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<ValidationFilter>();
        services.AddScoped<NotificationService>();
        return services;
    }
}
